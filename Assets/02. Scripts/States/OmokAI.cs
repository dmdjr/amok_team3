using System;
using System.Collections.Generic;
using static Constants;

public static class OmokAI
{
    private const int SEARCH_DEPTH = 3;       // 2~4(높을수록 강하지만 느려짐)
    private const int CANDIDATE_RADIUS = 2;   // 주변 후보 생성 반경
    private const int WIN_SCORE = 1_000_000;

    #region 최적 수 찾기
    public static (int row, int col)? GetBestMove(PlayerType[,] board, PlayerType aiType)
    {
        var humanType = (aiType == PlayerType.Player1) ? PlayerType.Player2 : PlayerType.Player1;

        // 1) 후보수 생성
        var candidates = GenerateCandidates(board, CANDIDATE_RADIUS);

        // 돌이 하나도 없으면 중앙
        if (candidates.Count == 0)
        {
            int mid = board.GetLength(0) / 2;
            return (mid, mid);
        }

        // 2) 즉시 승리 수
        foreach (var (r, c) in candidates)
        {
            if (board[r, c] != PlayerType.None) continue;

            board[r, c] = aiType;
            bool win = CheckWinFrom(board, r, c, aiType, needExactFiveForBlack: false);
            board[r, c] = PlayerType.None;

            if (win) return (r, c);
        }

        // 3) 상대 즉시 승리 막기
        foreach (var (r, c) in candidates)
        {
            if (board[r, c] != PlayerType.None) continue;

            board[r, c] = humanType;
            bool humanWin = CheckWinFrom(board, r, c, humanType, needExactFiveForBlack: false);
            board[r, c] = PlayerType.None;

            if (humanWin) return (r, c);
        }

        // 4) 알파베타
        int bestScore = int.MinValue;
        (int row, int col) bestMove = (-1, -1);

        foreach (var (r, c) in candidates)
        {
            if (board[r, c] != PlayerType.None) continue;

            board[r, c] = aiType;
            int score = AlphaBeta(board, SEARCH_DEPTH - 1, int.MinValue, int.MaxValue,
                                  isMaximizing: false,
                                  aiType: aiType, humanType: humanType,
                                  lastR: r, lastC: c);
            board[r, c] = PlayerType.None;

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = (r, c);
            }
        }

        return (bestMove != (-1, -1)) ? bestMove : null;
    }
   #endregion


   #region 알파베타 탐색
    private static int AlphaBeta(
        PlayerType[,] board,
        int depth,
        int alpha,
        int beta,
        bool isMaximizing,
        PlayerType aiType,
        PlayerType humanType,
        int lastR,
        int lastC)
    {
        if (depth <= 0)
            return Evaluate(board, aiType, humanType);

        // 마지막 수 기준 빠른 승패 체크
        if (CheckWinFrom(board, lastR, lastC, aiType, needExactFiveForBlack: false)) return WIN_SCORE + depth;
        if (CheckWinFrom(board, lastR, lastC, humanType, needExactFiveForBlack: false)) return -WIN_SCORE - depth;

        var candidates = GenerateCandidates(board, CANDIDATE_RADIUS);
        if (candidates.Count == 0) return 0;

        if (isMaximizing)
        {
            int best = int.MinValue;

            foreach (var (r, c) in candidates)
            {
                if (board[r, c] != PlayerType.None) continue;

                board[r, c] = aiType;
                int val = AlphaBeta(board, depth - 1, alpha, beta, false, aiType, humanType, r, c);
                board[r, c] = PlayerType.None;

                best = Math.Max(best, val);
                alpha = Math.Max(alpha, best);
                if (beta <= alpha) break;
            }

            return best;
        }
        else
        {
            int best = int.MaxValue;

            foreach (var (r, c) in candidates)
            {
                if (board[r, c] != PlayerType.None) continue;

                board[r, c] = humanType;
                int val = AlphaBeta(board, depth - 1, alpha, beta, true, aiType, humanType, r, c);
                board[r, c] = PlayerType.None;

                best = Math.Min(best, val);
                beta = Math.Min(beta, best);
                if (beta <= alpha) break;
            }

            return best;
        }
    }
    #endregion

    #region 후보 수 생성
    private static List<(int r, int c)> GenerateCandidates(PlayerType[,] board, int radius)
    {
        int n = board.GetLength(0);
        var set = new HashSet<(int r, int c)>();
        bool hasAnyStone = false;

        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                if (board[r, c] == PlayerType.None) continue;
                hasAnyStone = true;

                for (int dr = -radius; dr <= radius; dr++)
                    for (int dc = -radius; dc <= radius; dc++)
                    {
                        int nr = r + dr;
                        int nc = c + dc;
                        if (nr < 0 || nc < 0 || nr >= n || nc >= n) continue;
                        if (board[nr, nc] != PlayerType.None) continue;
                        set.Add((nr, nc));
                    }
            }
        }

        return hasAnyStone ? new List<(int r, int c)>(set) : new List<(int r, int c)>();
    }
    #endregion

    #region 평가&위협 계산
    private static int Evaluate(PlayerType[,] board, PlayerType aiType, PlayerType humanType)
    {
        const int OPEN4 = 100000;
        const int CLOSE4 = 30000;
        const int OPEN3 = 8000;
        const int CLOSE3 = 2000;
        const int OPEN2 = 300;

        int aiScore = CountThreats(board, aiType, OPEN4, CLOSE4, OPEN3, CLOSE3, OPEN2);
        int huScore = CountThreats(board, humanType, OPEN4, CLOSE4, OPEN3, CLOSE3, OPEN2);

        return aiScore - huScore;
    }

    private static int CountThreats(PlayerType[,] board, PlayerType me,
        int wOpen4, int wClose4, int wOpen3, int wClose3, int wOpen2)
    {
        int n = board.GetLength(0);
        int score = 0;

        (int dr, int dc)[] dirs = { (1, 0), (0, 1), (1, 1), (1, -1) };

        foreach (var (dr, dc) in dirs)
        {
            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    int er = r + dr * 4;
                    int ec = c + dc * 4;
                    if (er < 0 || ec < 0 || er >= n || ec >= n) continue;

                    int meCnt = 0, emptyCnt = 0;

                    for (int k = 0; k < 5; k++)
                    {
                        int nr = r + dr * k;
                        int nc = c + dc * k;
                        var v = board[nr, nc];

                        if (v == me) meCnt++;
                        else if (v == PlayerType.None) emptyCnt++;
                        else { meCnt = -999; break; }
                    }
                    if (meCnt < 0) continue;

                    int lr = r - dr, lc = c - dc;
                    int rr = r + dr * 5, rc = c + dc * 5;

                    bool blockedLeft =
                        !(lr >= 0 && lc >= 0 && lr < n && lc < n) ||
                        (board[lr, lc] != PlayerType.None);

                    bool blockedRight =
                        !(rr >= 0 && rc >= 0 && rr < n && rc < n) ||
                        (board[rr, rc] != PlayerType.None);

                    bool isOpen = !blockedLeft && !blockedRight;
                    bool isClose = (blockedLeft ^ blockedRight);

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
    #endregion


    #region 승리 판정
    private static bool CheckWinFrom(PlayerType[,] board, int r, int c, PlayerType who, bool needExactFiveForBlack)
    {
        if (who == PlayerType.None) return false;

        (int dr, int dc)[] dirs = { (1, 0), (0, 1), (1, 1), (1, -1) };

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
                if (cnt == 5) return true;
            }
        }
        return false;
    }
    #endregion

    private static int CountDir(PlayerType[,] board, int r, int c, int dr, int dc, PlayerType who)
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