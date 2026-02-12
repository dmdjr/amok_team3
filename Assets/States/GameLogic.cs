using UnityEngine;
using static Constants;

public class GameLogic
{
    // 화면에 Block을 제어하기 위한 변수
    public BlockController blockController;

    // 보드의 상태
    private PlayerType[,] _board;

    // 플레이어 상태 변수
    public BaseState playerAState;
    public BaseState playerBState;

    // 현재 상태를 나타내는 변수
    private BaseState _currentState;

    // 게임의 결과
    public enum GameResult { None, Win, Lose, Draw }

    // 보드 정보
    public PlayerType[,] Board { get { return _board; } }

    public GameLogic(GameType gameType, BlockController blockController)
    {
        Debug.Log("GameLogic 생성");
        // BlockController 할당
        this.blockController = blockController;

        // 보드 정보 초기화
        _board = new PlayerType[BOARD_SIZE, BOARD_SIZE];

        // GameType에 따른 초기화 작업 수행
        switch (gameType)
        {
            case GameType.SinglePlay:
                // 싱글 플레이어 모드 초기화 작업
                playerAState = new PlayerState(true);
                playerBState = new AIState(false);

                // 초기 상태 설정 (예: 플레이어 A부터 시작)
                SetState(playerAState);
                break;
            case GameType.DualPlay:
                // 듀얼 플레이어 모드 초기화 작업
                playerAState = new PlayerState(true);
                playerBState = new PlayerState(false);

                // 초기 상태 설정 (예: 플레이어 A부터 시작)
                SetState(playerAState);
                break;
        }
    }

    // 턴 바뀔 때 호출되는 메서드 (상태 전환 메서드)
    public void SetState(BaseState newState)
    {
        _currentState?.OnExit(this);
        _currentState = newState;
        _currentState.OnEnter(this);
        Debug.Log("현재 플레이어: " + (_currentState == playerAState ? "Player1" : "Player2"));
    }

    // **착수 가능한지 확인하는 메서드 분리, 렌주룰 적용하기
    public bool isPlaceable(int index)
    {
        var row = index / BOARD_SIZE;
        var col = index % BOARD_SIZE;

        return _board[row, col] == PlayerType.None;
    }

    // **마커 그리기
    public void DrawMarker(int index, PlayerType playerType)
    {
        var row = index / BOARD_SIZE;
        var col = index % BOARD_SIZE;

        blockController.PlaceMarker(index, playerType);
    }

    // **마커 데이터 수정
    public void PlaceMarker(int index, PlayerType playerType)
    {
        var row = index / BOARD_SIZE;
        var col = index % BOARD_SIZE;
        if (_board[row, col] != PlayerType.None)
            return; // 이미 마커가 있는 경우 착수 불가
        
        _board[row, col] = playerType;
    }

    // **마커 되돌리기 메서드
    public void RevertMarker(int index)
    {
        var row = index / BOARD_SIZE;
        var col = index % BOARD_SIZE;

        _board[row, col] = PlayerType.None;

        blockController.ClearMarker(index);
    }

    // 턴 변경
    public void ChangeGameState()
    {
        if (_currentState == playerAState)
        {
            SetState(playerBState);
        }
        else
        {
            SetState(playerAState);
        }
    }

    // 게임 결과 확인
    public GameResult CheckGameResult()
    {
        if (TicTacToeAI.CheckGameWin(PlayerType.Player1, _board)) { return GameResult.Win; }
        if (TicTacToeAI.CheckGameWin(PlayerType.Player2, _board)) { return GameResult.Lose; }
        if (TicTacToeAI.CheckGameDraw(_board)) { return GameResult.Draw; }
        return GameResult.None;
    }

    // 게임오버 처리
    public void EndGame(GameResult gameResult)
    {
        string resultStr = "";
        switch (gameResult)
        {
            case GameResult.Win:
                resultStr = "Player1 승리!";
                break;
            case GameResult.Lose:
                resultStr = "Player2 승리!";
                break;
            case GameResult.Draw:
                resultStr = "무승부";
                break;
        }

        // GameManager.Instance.OpenConfirmPanel(resultStr, () =>
        // {
        //     GameManager.Instance.ChangeToMainScene();
        // });

        Debug.Log("게임 종료: " + gameResult.ToString());
    }

    // 매 프레임마다 호출되는 업데이트 메서드, 게임 매니저에서 호출 필요
    public void UpdateTick()
    {
        // 현재 상태(PlayerState 등)에게 시간을 계산하라고 전달
        _currentState?.OnUpdate(this);
    }
}