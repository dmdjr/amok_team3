using System.Threading.Tasks;
using UnityEngine;
using static Constants;

public class AIState : BaseState
{
    private PlayerType _playerType;
    private bool _isCalculating = false;

    public AIState(bool isFirstPlayer)
    {
        _playerType = isFirstPlayer ? PlayerType.Player1 : PlayerType.Player2;
    }

    public override void HandleMove(GameLogic gameLogic, int index)
    {
        ProcessMove(gameLogic, index, _playerType);
    }

    public override void HandleNextTurn(GameLogic gameLogic)
    {
        gameLogic.ChangeGameState();
    }

    public override async void OnEnter(GameLogic gameLogic)
    {
        base.OnEnter(gameLogic);
        _isCalculating = true;

        // 렌주룰/착수불가 칸을 AI 후보에서 제거하기 위한 마스킹 보드 생성
        var maskedBoard = AIMaskHelper.BuildMaskedBoard(gameLogic, _playerType);

        // AI 계산
        var result = await Task.Run(() => OmokAI.GetBestMove(maskedBoard, _playerType));

        _isCalculating = false;
        
        if (result.HasValue)
        {
            int row = result.Value.row;
            int col = result.Value.col;
            int index = row * BOARD_SIZE + col;

            // 안전장치: 한 번 더 합법수인지 확인
            if (gameLogic.IsPlaceable(index, _playerType))
            {
                HandleMove(gameLogic, index);
                return;
            }
        }

        // 극단 케이스(합법수가 없거나 AI가 못 고른 경우): 턴 넘김
        HandleNextTurn(gameLogic);
    }

    public override void OnExit(GameLogic gameLogic)
    {
        // AI는 보통 구독 해제할 이벤트가 없음
    }

    protected override void OnTimeout(GameLogic gameLogic)
    {
        // AI 시간 초과 시 턴 넘김(팀 룰에 맞게)
        HandleNextTurn(gameLogic);
    }


}