using System.Collections.Generic;
using UnityEngine;

public static class SimpleAI
{
    public static (int row, int col)? GetRandomMove(Constants.PlayerType[,] board)
    {
        List<(int row, int col)> emptyCells = new List<(int row, int col)>();

        // 1. 보드 전체를 돌며 빈칸(None)을 모두 찾음
        for (int row = 0; row < board.GetLength(0); row++)
        {
            for (int col = 0; col < board.GetLength(1); col++)
            {
                if (board[row, col] == Constants.PlayerType.None)
                {
                    emptyCells.Add((row, col));
                }
            }
        }

        // 2. 빈칸이 있다면 그중 랜덤하게 하나 선택
        if (emptyCells.Count > 0)
        {
            int randomIndex = Random.Range(0, emptyCells.Count);
            return emptyCells[randomIndex];
        }

        // 3. 빈칸이 없으면 null 반환 (무승부 상황 등)
        return null;
    }
}