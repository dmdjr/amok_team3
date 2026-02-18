using UnityEngine;

public class PlayerState : BaseState
{
    private Constants.PlayerType _playerType;
    private int selectedIndex = -1;

    public PlayerState(bool isFirstPlayer)
    {
        _playerType = isFirstPlayer ? Constants.PlayerType.Player1 : Constants.PlayerType.Player2;
    }

    // 턴 변경
    public override void HandleNextTurn(GameLogic gameLogic)
    {
        gameLogic.ChangeGameState();
    }

    // 상태 진입 시 로직
    public override void OnEnter(GameLogic gameLogic)
    {
        base.OnEnter(gameLogic);
        selectedIndex = -1;
        
        gameLogic.BoardController.onBlockClicked = (blockIndex) =>
        {
            // 오목판이 클릭되었을 때 처리할 로직
            HandleMove(gameLogic, blockIndex);
        };

        GameManager.Instance.onPlaceButtonClicked = () => // GamePanelController의 착수 버튼 클릭 이벤트에 연결
        {
            OnConfirmButtonClicked(gameLogic);
        };

        // 현재 턴 정보 UI 업데이트
        // GameManager.Instance.SetGameTurn(_playerType);
    }

    public override void HandleMove(GameLogic gameLogic, int index)
    {
        if (selectedIndex != -1 && selectedIndex != index) gameLogic.RevertMarker(selectedIndex);

        selectedIndex = index;
        if (gameLogic.IsPlaceable(index, _playerType))
        {
            // 착수 버튼 활성화
            // GameManager.Instance.EnablePlaceButton(true);
            gameLogic.DrawMarker(index, _playerType);
        }
    }

    public override void OnExit(GameLogic gameLogic)
    {
        gameLogic.BoardController.onBlockClicked = null;
        GameManager.Instance.onPlaceButtonClicked = null;
    }

    protected override void OnTimeout(GameLogic gameLogic)
    {
        Debug.Log("플레이어 타임아웃, 턴 넘김");
        HandleNextTurn(gameLogic);
    }

    public void OnConfirmButtonClicked(GameLogic gameLogic)
    {
        if (selectedIndex != -1)
        {
            ProcessMove(gameLogic, selectedIndex, _playerType);
            selectedIndex = -1; // 확정 후 초기화
        }
    }
}