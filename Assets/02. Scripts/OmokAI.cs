using System;
using System.Collections.Generic;
using UnityEngine;

public static class OmokAI
{
    // 조절 파라미터(일단 상수로, 나중에 Constants/Config로 빼면 좋음)
    private const int SEARCH_DEPTH = 3;       // 2~4 권장
    private const int CANDIDATE_RADIUS = 2;   // 주변 2칸
    private const int WIN_SCORE = 1_000_000;

    public static (int row, int col)? GetBestMove(Constants.PlayerType[,] board, Constants.PlayerType aiType)
    {
        var humanType = (aiType == Constants.PlayerType.Player1) ? Constants.PlayerType.Player2 : Constants.PlayerType.Player1;

        // 1) 후보수 생성 (주변 N칸)
        var candidates = GenerateCandidates(board, CANDIDATE_RADIUS);

        // 돌이 하나도 없으면 중앙
        if (candidates.Count == 0)
        {
            int mid = board.GetLength(0) / 2;
            return (mid, mid);
        }

        int bestScore = int.MinValue;
        (int row, int col) bestMove = (-1, -1);

        // 2) 전술 우선: 즉시 승리 수가 있으면 바로 둠
        foreach (var (r, c) in candidates)
        {
            if (board[r, c] != Constants.PlayerType.None) continue;

            board[r, c] = aiType;
            bool win = CheckWinFrom(board, r, c, aiType, needExactFiveForBlack: false); // 렌주(흑 장목 금지)는 별도 처리 권장
            board[r, c] = Constants.PlayerType.None;

            if (win) return (r, c);
        }

        // 3) 전술 우선: 상대 즉시 승리 막기
        foreach (var (r, c) in candidates)
        {
            if (board[r, c] != Constants.PlayerType.None) continue;

            board[r, c] = humanType;
            bool humanWin = CheckWinFrom(board, r, c, humanType, needExactFiveForBlack: false);
            board[r, c] = Constants.PlayerType.None;

            if (humanWin) return (r, c); // 막아야 함
        }

        // 4) 알파베타 탐색
        foreach (var (r, c) in candidates)
        {
            if (board[r, c] != Constants.PlayerType.None) continue;

            // (선택) 렌주룰이 흑에게 적용되고 AI가 흑이면 금수 체크해서 제외해야 함
            // if (aiType == Black && IsForbidden(board, r, c, aiType)) continue;

            board[r, c] = aiType;
            int score = AlphaBeta(board, SEARCH_DEPTH - 1, int.MinValue, int.MaxValue, false, aiType, humanType, lastR: r, lastC: c);
            board[r, c] = Constants.PlayerType.None;

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = (r, c);
            }
        }

        if (bestMove != (-1, -1)) return bestMove;
        return null;
    }

    private static int AlphaBeta(
        Constants.PlayerType[,] board,
        int depth,
        int alpha,
        int beta,
        bool isMaximizing,
        Constants.PlayerType aiType,
        Constants.PlayerType humanType,
        int lastR,
        int lastC)
    {
        // 종료 조건: 깊이
        if (depth <= 0)
            return Evaluate(board, aiType, humanType);

        // 마지막 수로 즉시 승패 체크(성능 중요)
        // 마지막 수가 aiType일 수도 humanType일 수도 있으니 둘 다 확인
        if (CheckWinFrom(board, lastR, lastC, aiType, needExactFiveForBlack: false)) return WIN_SCORE + depth;
        if (CheckWinFrom(board, lastR, lastC, humanType, needExactFiveForBlack: false)) return -WIN_SCORE - depth;

        var candidates = GenerateCandidates(board, CANDIDATE_RADIUS);

        if (candidates.Count == 0)
            return 0; // 비정상 케이스 (보드가 비었거나)

        if (isMaximizing)
        {
            int best = int.MinValue;

            foreach (var (r, c) in candidates)
            {
                if (board[r, c] != Constants.PlayerType.None) continue;

                board[r, c] = aiType;
                int val = AlphaBeta(board, depth - 1, alpha, beta, false, aiType, humanType, r, c);
                board[r, c] = Constants.PlayerType.None;

                best = Math.Max(best, val);
                alpha = Math.Max(alpha, best);
                if (beta <= alpha) break; // 가지치기
            }

            return best;
        }
        else
        {
            int best = int.MaxValue;

            foreach (var (r, c) in candidates)
            {
                if (board[r, c] != Constants.PlayerType.None) continue;

                board[r, c] = humanType;
                int val = AlphaBeta(board, depth - 1, alpha, beta, true, aiType, humanType, r, c);
                board[r, c] = Constants.PlayerType.None;

                best = Math.Min(best, val);
                beta = Math.Min(beta, best);
                if (beta <= alpha) break; // 가지치기
            }

            return best;
        }
    }

    // 후보수: 놓인 돌 주변 radius 안의 빈 칸만
    private static List<(int r, int c)> GenerateCandidates(Constants.PlayerType[,] board, int radius)
    {
        int n = board.GetLength(0);
        var set = new HashSet<(int r, int c)>();
        bool hasAnyStone = false;

        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                if (board[r, c] == Constants.PlayerType.None) continue;
                hasAnyStone = true;

                for (int dr = -radius; dr <= radius; dr++)
                for (int dc = -radius; dc <= radius; dc++)
                {
                    int nr = r + dr;
                    int nc = c + dc;
                    if (nr < 0 || nc < 0 || nr >= n || nc >= n) continue;
                    if (board[nr, nc] != Constants.PlayerType.None) continue;
                    set.Add((nr, nc));
                }
            }
        }

        if (!hasAnyStone) return new List<(int r, int c)>();
        return new List<(int r, int c)>(set);
    }

    // 평가함수: 위협 기반(간단 버전)
    // - 열린4/닫힌4/열린3 중심으로 점수 부여
    private static int Evaluate(Constants.PlayerType[,] board, Constants.PlayerType aiType, Constants.PlayerType humanType)
    {
        // 가중치(조정 가능)
        const int OPEN4  = 100000;
        const int CLOSE4 = 30000;
        const int OPEN3  = 8000;
        const int CLOSE3 = 2000;
        const int OPEN2  = 300;

        int aiScore = 0;
        int huScore = 0;

        aiScore += CountThreats(board, aiType, OPEN4, CLOSE4, OPEN3, CLOSE3, OPEN2);
        huScore += CountThreats(board, humanType, OPEN4, CLOSE4, OPEN3, CLOSE3, OPEN2);

        return aiScore - huScore;
    }

    private static int CountThreats(Constants.PlayerType[,] board, Constants.PlayerType me,
        int wOpen4, int wClose4, int wOpen3, int wClose3, int wOpen2)
    {
        int n = board.GetLength(0);
        int score = 0;

        // 4방향
        (int dr, int dc)[] dirs = { (1,0), (0,1), (1,1), (1,-1) };

        // 모든 칸에서 라인 윈도우(길이 5)를 훑으며 패턴 카운트
        // 성능이 부담되면: "후보 근처만" 또는 "최근 수 주변만"으로 축소 가능
        foreach (var (dr, dc) in dirs)
        {
            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    // 길이 5 윈도우가 보드 안에 들어오는 시작점만
                    int er = r + dr * 4;
                    int ec = c + dc * 4;
                    if (er < 0 || ec < 0 || er >= n || ec >= n) continue;

                    int meCnt = 0, emptyCnt = 0;
                    bool blockedLeft = false, blockedRight = false;

                    // 5칸
                    for (int k = 0; k < 5; k++)
                    {
                        int nr = r + dr * k;
                        int nc = c + dc * k;
                        var v = board[nr, nc];
                        if (v == me) meCnt++;
                        else if (v == Constants.PlayerType.None) emptyCnt++;
                        else { meCnt = -999; break; } // 상대 돌 섞이면 무효
                    }
                    if (meCnt < 0) continue;

                    // 양끝 열림/막힘 판단(닫힌/열린 구분)
                    int lr = r - dr, lc = c - dc;
                    int rr = r + dr * 5, rc = c + dc * 5;
                    blockedLeft  = !(lr >= 0 && lc >= 0 && lr < n && lc < n) || (board[lr, lc] != Constants.PlayerType.None);
                    blockedRight = !(rr >= 0 && rc >= 0 && rr < n && rc < n) || (board[rr, rc] != Constants.PlayerType.None);

                    bool isOpen = !blockedLeft && !blockedRight;
                    bool isClose = (blockedLeft ^ blockedRight); // 한쪽만 막힘

                    // 점수화(단순 모델)
                    if (meCnt == 4 && emptyCnt == 1)
                        score += isOpen ? wOpen4 : (isClose ? wClose4 : 0);

                    else if (meCnt == 3 && emptyCnt == 2)
                        score += isOpen ? wOpen3 : (isClose ? wClose3 : 0);

                    else if (meCnt == 2 && emptyCnt == 3)
                        score += isOpen ? wOpen2 : 0;
                }
            }
        }

        return score;
    }

    // “방금 둔 수” 기준 승리 체크(성능용)
    // needExactFiveForBlack: 렌주 적용 시 흑은 5목만 승리(6목은 금수) 처리를 하고 싶다면 true로 확장
    private static bool CheckWinFrom(Constants.PlayerType[,] board, int r, int c, Constants.PlayerType who, bool needExactFiveForBlack)
    {
        if (who == Constants.PlayerType.None) return false;

        (int dr, int dc)[] dirs = { (1,0), (0,1), (1,1), (1,-1) };
        int n = board.GetLength(0);

        foreach (var (dr, dc) in dirs)
        {
            int cnt = 1;
            cnt += CountDir(board, r, c, dr, dc, who);
            cnt += CountDir(board, r, c, -dr, -dc, who);

            if (!needExactFiveForBlack)
            {
                if (cnt >= 5) return true;
            }
            else
            {
                // 흑만 5목 정확히 승리 같은 룰을 쓰려면 여기서 분기
                if (cnt == 5) return true;
            }
        }
        return false;
    }

    private static int CountDir(Constants.PlayerType[,] board, int r, int c, int dr, int dc, Constants.PlayerType who)
    {
        int n = board.GetLength(0);
        int cnt = 0;
        int nr = r + dr, nc = c + dc;
        while (nr >= 0 && nc >= 0 && nr < n && nc < n && board[nr, nc] == who)
        {
            cnt++;
            nr += dr;
            nc += dc;
        }
        return cnt;
    }
}
