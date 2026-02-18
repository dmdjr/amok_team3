public class AIState : BaseState
{
    private Constants.PlayerType _playerType;

    public AIState(bool isFirstPlayer)
    {
        _playerType = isFirstPlayer ? Constants.PlayerType.Player1 : Constants.PlayerType.Player2;
    }

    public override void HandleMove(GameLogic gameLogic, int index)
    {
        ProcessMove(gameLogic, index, _playerType);
    }

    public override void HandleNextTurn(GameLogic gameLogic)
    {
        gameLogic.ChangeGameState();
    }

    public override void OnEnter(GameLogic gameLogic)
    {
        // AI 상태 진입 시 UI 업데이트
        // GameManager.Instance.SetGameTurn(_playerType);

        // AI의 착수 로직 호출
        var board = gameLogic.Board;
        var result = TicTacToeAI.GetBestMove(board);
        // var result = OmokAI.GetBestMove(board);

        // 착수 위치가 반환되면 착수 처리
        if (result.HasValue)
        {
            int row = result.Value.row;
            int col = result.Value.col;
            int index = row * Constants.BOARD_SIZE + col;

            HandleMove(gameLogic, index);
        }
    }

    public override void OnExit(GameLogic gameLogic)
    {
    }

    protected override void OnTimeout(GameLogic gameLogic)
    {
        throw new System.NotImplementedException();
    }
}