using UnityEngine;
using static Constants;

public struct Marker
{
    public int type;
    public (int, int) index;
    
    // int값에 대입시 자동으로 형변환 되어 type 반환
    public static implicit operator int(Marker marker) => marker.type;
}

public static class CheckGameProgress
{
    #region 승패 체크
    // “방금 둔 수” 기준 승리 체크(성능용)
    public static bool CheckGameWin(PlayerType who, PlayerType[,] board, int r, int c, bool needExactFiveForBlack)
    {
        if (who == PlayerType.None) return false;

        (int dr, int dc)[] dirs = { (1, 0), (0, 1), (1, 1), (1, -1) };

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
    public static bool CheckGameDraw(int totalMoves)
    {
        return (totalMoves == BOARD_SIZE * BOARD_SIZE);
    }
    #endregion

    #region 렌주룰 체크
    // 렌주룰 위반인지 체크, 위반일 경우 true 반환 / 위반이 아닐 시 false 반환
    public static bool IsRenjuViolate(PlayerType who, PlayerType[,] board, int row, int col)
    {
        if (who == PlayerType.Player2 || who == PlayerType.None)
            return false;

        board[row, col] = who;

        int doubleThreeCount = 0, doubleFourCount = 0;
        (int dr, int dc)[] dirs = { (1, 0), (0, 1), (1, 1), (1, -1) };

        foreach (var (dr, dc) in dirs)
        {
            Marker[] line = CountRenjuDir(who, board, row, col, dr, dc);

            // 장목이라면 true반환
            if (CheckOverLine(line))
            {
                board[row, col] = PlayerType.None;
                return true;
            }
            
            // 3 3이나 4 4를 위반했다면 true반환
            CheckRenjuDoubleViolate(line, ref doubleThreeCount, ref doubleFourCount);
            if (doubleThreeCount >= 2 || doubleFourCount >= 2)
            {
                board[row, col] = PlayerType.None;
                return true;
            }
        }

        board[row, col] = PlayerType.None;
        return false;
    }

    private static void CheckRenjuDoubleViolate(Marker[] line, ref int doubleThreeCount, ref int doubleFourCount)
    {
        int fourPrevPos = -99; 
        int threePrevPos = -99;
        
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == 0)
            {
                line[i].type = 1; // 빈 곳에 두어봄
                int left = 0; 
                int right = 0;

                // 연속된 돌의 갯수 
                int count = CheckLength(line, out left, out right, i);

                // 발견된 연속된 값이 중앙값을 포함하지 않는다면 넘어감
                if (left + 1 > 5 && right - 1 < 5)
                {
                    line[i].type = 0;
                    continue;
                }
                
                // 5일 시, 4로 판정
                if (count == 5)
                {
                    if (Mathf.Abs((left + 1) - fourPrevPos) >= 2)
                    {
                        fourPrevPos = left + 1;
                        doubleFourCount++;
                    }
                }
                // 4일 시, 여러 조건 체크 후 3인지 판정
                else if (count == 4)
                {
                    if (Mathf.Abs((left + 1) - threePrevPos) >= 2)
                    {
                        if (left >= 0 && right < line.Length && line[left] == 0 && line[right] == 0)
                        {
                            if (CanBeFive(line, left, right))
                            {
                                threePrevPos = left + 1;
                                doubleThreeCount++;
                            }
                        }
                    }
                }

                line[i].type = 0;
            }
        }
    }

    // 연속된 돌의 길이 찾기
    private static int CheckLength(Marker[] line, out int left, out int right, int index)
    {
        int count = 1;
        
        // 왼쪽 방향 탐색
        for (left = index - 1; left >= 0; left--)
        {
            if (line[left] == 1) count++;
            else break;
        }
        // 오른쪽 방향 탐색
        for (right = index + 1; right < line.Length; right++)
        {
            if (line[right] == 1) count++;
            else break;
        }

        return count;
    }
    
    // 한개를 추가할 시 정확히 5가 되는지 판별
    private static bool CanBeFive(Marker[] line, int left, int right)
    {
        if (left < 0 || line[left] != 0 ||
            right >= line.Length || line[right] != 0)
            return false;

        int l = 0;
        int r = 0;
        
        line[left].type = 1;
        int leftLength = CheckLength(line, out l, out r, left);
        line[left].type = 0;

        line[right].type = 1;
        l = 0; r = 0;
        int rightLength = CheckLength(line, out l, out r, right);
        line[right].type = 0;

        return (leftLength == 5 && rightLength == 5);
    }
    
    // 장목인지 체크
    private static bool CheckOverLine(Marker[] line)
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
    private static Marker[] CountRenjuDir(PlayerType who, PlayerType[,] board, int row, int col, int dr, int dc)
    {
        Marker[] line = new Marker[11];

        for (int i = -5; i <= 5; i++)
        {
            int nowRow = row + (dr * i);
            int nowCol = col + (dc * i);

            // 보드 범위 바깥으로 넘어갈 시, -1로 저장
            if (nowRow < 0 || nowCol < 0 || nowRow >= BOARD_SIZE || nowCol >= BOARD_SIZE)
            {
                line[i + 5].type = -1;
                line[i + 5].index = ( -1, -1);
            }
            else
            {
                line[i + 5].type = (int)board[nowRow, nowCol];
                line[i + 5].index = (row, col);
            }
        }

        return line;
    }
    #endregion
    
    #region 이전, 임시용 렌주로직
    private static bool CanBeFour(Marker[] line)
    {
        int count = 0;
        
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == 0)
            {
                line[i].type = 1;
                
                // 5개가 된다면 count 증가
                int left = 0;
                int right = 0;
                int length = CheckLength(line, out left, out right, i);
                if (length == 4) count++;

                if (count == 2) return true;
                
                line[i].type = 0;
            }
        }
        
        return false;
    }
    
    // 3인지 체크
    private static int CheckThreeCount(int[] line)
    {
        int isFound = 0;
        int previousPos = -99;
        
        for (int i = 2; i < line.Length - 2; i++)
        {
            if (line[i] != 0) continue;
         
            // 빈 칸이라면 그 곳에 한번 흑돌을 놔본다
            line[i] = 1;
            
            // 열린 4인치 체크
            if (IsOpenedFour(line, out int startPos))
            {
                if (Mathf.Abs(startPos - previousPos) >= 2)
                {
                    isFound++;
                    previousPos = startPos;
                }
            }
            
            line[i] = 0;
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

    // 4인지 체크
    private static int CheckFourCount(Marker[] line)
    {
        int blackCount = 0;
        int isFound = 0;
        int position = 0;
        int lastPosition = 0;
        
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] != 0) continue;
         
            // 빈 칸이라면 그 곳에 한번 흑돌을 놔본다
            line[i].type = 1;
            // 빈칸에 흑돌을 놨을 때, 5가 성사되는지 체크
            for (int j = 0; j < line.Length; j++)
            {
                if (line[j] == 1) 
                    blackCount++;
                else 
                    blackCount = 0;

                // 5가 되는 흑돌의 중간 값 저장
                if (blackCount == 3) position = j;

                // 이전 성사된 5의 중간 위치 값과 위치가 1 이상 차이 날 때 
                if (blackCount == 5 && !CheckOverLine(line)
                    && (Mathf.Abs(position - lastPosition) >= 2))
                {
                    lastPosition = position;
                    blackCount = 0;
                    isFound++;
                }
            }
            
            blackCount = 0;
            line[i].type = 0;
        }

        return isFound;
    }
    #endregion
    
}
