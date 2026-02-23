using UnityEngine;
using static Constants;

public static class AIMaskHelper
{
    // GameLogic의 렌주/착수 가능 규칙을 반영
    // AI가 착수 가능한 위치 확인
    public static PlayerType[,] BuildMaskedBoard(GameLogic gameLogic, PlayerType aiType)
    {
        var src = gameLogic.Board;
        int n = src.GetLength(0);

        // 원본 복제
        PlayerType[,] masked = (PlayerType[,])src.Clone();

        // 상대 타입
        PlayerType opp = (aiType == PlayerType.Player1) ? PlayerType.Player2 : PlayerType.Player1;

        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                if (src[r, c] != PlayerType.None) continue;

                int index = r * BOARD_SIZE + c;

                // 렌주룰 포함 착수 가능한지 확인
                if (!gameLogic.IsPlaceable(index, aiType))
                {
                    // AI가 선택 못 하도록 막아버림(상대 돌로 처리)
                    masked[r, c] = opp;
                }
            }
        }

        return masked;
    }
}