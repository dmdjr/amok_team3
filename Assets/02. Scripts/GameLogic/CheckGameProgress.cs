using UnityEngine;
using static Constants;

public static class CheckGameProgress
{
    #region 승패 체크
    // “방금 둔 수” 기준 승리 체크(성능용)
    public static bool CheckGameWin(PlayerType who, PlayerType[,] board, int r, int c, bool needExactFiveForBlack)
    {
        if (who == PlayerType.None) return false;

        (int dr, int dc)[] dirs = { (1,0), (0,1), (1,1), (1,-1) };

        foreach (var (dr, dc) in dirs)
        {
            int cnt = 1;
            cnt += CountDir(who, board, r, c, dr, dc);
            cnt += CountDir(who, board, r, c, -dr, -dc);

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

    private static int CountDir(PlayerType who, PlayerType[,] board, int r, int c, int dr, int dc)
    {
        int boardLength = board.GetLength(0);
        int cnt = 0;
        int nr = r + dr, nc = c + dc;
        
        while (nr >= 0 && nc >= 0 && 
               nr < boardLength && nc < boardLength && 
               board[nr, nc] == who)
        {
            cnt++;
            nr += dr;
            nc += dc;
        }
        
        return cnt;
    }
    #endregion
    
    #region 무승부 체크
    public static bool CheckGameDraw(PlayerType[,] board, int row, int col)
    {
        return false;
    }
    #endregion
    
    #region 렌주룰 체크
    // 렌주룰 위반인지 체크, 위반일 경우 true 반환 / 위반이 아닐 시 false 반환
    public static bool CheckRenjuViolate(PlayerType who, PlayerType[,] board, int row, int col)
    {
        if (who == PlayerType.Player2 || who == PlayerType.None)
            return false;

        board[row, col] = who;

        int doubleThreeCount = 0, doubleFourCount = 0;
        (int dr, int dc)[] dirs = { (1,0), (0,1), (1,1), (1,-1) };
        
        foreach (var (dr, dc) in dirs)
        {
            int[] line = CountRenjuDir(who, board, row, col, dr, dc);
            
            // 장목이라면 true반환
            if (CheckOverLine(line)) return true;
            
            // 4 4이라면 count 증가
            doubleFourCount += CheckDoubleFour(line);
            if (doubleFourCount >= 2) return true;
            
            // 3 3이라면 count 증가
            doubleThreeCount += CheckDoubleThree(line);
            if (doubleThreeCount >= 2) return true;
        }
        
        return false;
    }
    
    // 3 3인지 체크
    private static int CheckDoubleThree(int[] line)
    {
        int isFound = 0;
        int startPos = -99;
        int previousPos = -99;
        
        for (int i = 1; i < line.Length - 1; i++)
        {
            // 빈 칸이라면 그 곳에 한번 흑돌을 놔본다
            if (line[i] == 0)
            {
                line[i] = 1;

                if (IsOpenedFour(line, out startPos))
                {
                    if (Mathf.Abs(startPos - previousPos) >= 2)
                    {
                        isFound++;
                        previousPos = startPos;
                    }
                }
                
                line[i] = 0;
            }
        }

        return isFound;
    }

    private static bool IsOpenedFour(int[] line, out int startPos)
    {
        for (int i = 0; i <= line.Length - 6; i++)
        {
            if (line[i] == 0 && line[i + 5] == 0)
            {
                bool isOpen = true;
                // 안의 네 칸이 전부 흑돌일 경우를 체크
                for (int j = i + 1; j < i + 5; j++)
                {
                    if (line[j] != 1)
                    {
                        isOpen = false;
                        break;
                    }
                }

                if (isOpen)
                {
                    startPos = i;
                    return true;
                }
            }
        }

        startPos = -99;
        return false;
    }
    
    // 4 4인지 체크
    private static int CheckDoubleFour(int[] line)
    {
        int blackCount = 0;
        int isFound = 0;
        int position = 0;
        int lastPosition = 0;
        
        for (int i = 0; i < line.Length; i++)
        {
            // 빈 칸이라면 그 곳에 한번 흑돌을 놔본다
            if (line[i] == 0)
            {
                line[i] = 1;
                // 빈칸에 흑돌을 놨을 때, 5가 성사되는지 체크
                for (int j = 0; j < line.Length; j++)
                {
                    if (line[j] == 1) 
                        blackCount++;
                    else 
                        blackCount = 0;

                    // 5가 되는 흑돌의 중간 값 저장
                    if (blackCount == 3)
                        position = j;

                    if (blackCount == 5 && !CheckOverLine(line))
                    {
                        // 이전 성사된 5의 중간 위치 값과 위치가 1 이상 차이 날 때 
                        if (Mathf.Abs(position - lastPosition) >= 2)
                        {
                            lastPosition = position;
                            blackCount = 0;
                            isFound++;
                        }
                    }
                }
                
                blackCount = 0;
                line[i] = 0;
            }
        }

        return isFound;
    }
    
    // 장목인지 체크
    private static bool CheckOverLine(int[] line)
    {
        int count = 0;
        
        foreach (var marker in line)
        {
            if (marker == 1)
            {
                count++;
                if (count >= 6)
                    return true;
            }
            else
                count = 0;
        }

        return false;
    }
    
    // 놓을 곳 기준으로 한 줄을 line 배열에 받아옴
    private static int[] CountRenjuDir(PlayerType who, PlayerType[,] board, int row, int col, int dr, int dc)
    {
        int[] line = new int[9];
            
        for (int i = -4; i <= 4; i++)
        {
            int nowRow = row + (dr * i);
            int nowCol = col + (dc * i);

            // 보드 범위 바깥으로 넘어갈 시, -1로 저장
            if (nowRow < 0 || nowCol < 0 || nowRow >= BOARD_SIZE || nowCol >= BOARD_SIZE)
                line[i + 4] = -1;
            else
                line[i + 4] = (int)board[nowRow, nowCol];
        }

        return line;
    }
    #endregion
}
