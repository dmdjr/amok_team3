using UnityEngine;
using static Constants;

public static class CheckGameProgress
{
    public static bool CheckGameWin(PlayerType playerType, PlayerType[,] board, int row, int col)
    {
        return false;
    }
    
    // “방금 둔 수” 기준 승리 체크(성능용)
    private static bool CheckGameWin(PlayerType[,] board, int r, int c, PlayerType who, bool needExactFiveForBlack)
    {
        if (who == PlayerType.None) return false;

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
                if (cnt == 5) return true;
            }
        }
        return false;
    }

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
    
    public static bool CheckGameDraw(PlayerType[,] board, int row, int col)
    {
        return false;
    }

    public static bool CheckReuju(PlayerType[,] board, int row, int col)
    {
        return false;
    }
}
