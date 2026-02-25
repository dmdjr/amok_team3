using System;
using UnityEngine;
using static Constants;

public class GameLogic
{
    // 게임의 결과             진행중, 승리, 패배, 무승부
    public enum GameResult { None, Win, Lose, Draw }

    private PlayerType _currentPlayer;  // 현재 턴인 플레이어
    // 결과 체크할 때 전달할 현재 놓을 Board 좌표
    private int row = -1;
    private int col = -1;
    private PlayerType _me;
    private GameType _currentGameType;

    // ------------- 보드 ----------- 
    private PlayerType[,] _board;
    public PlayerType[,] Board => _board;

    // ------------- 블록 컨트롤러 ----------- 
    private BoardController _boardController;
    public BoardController BoardController => _boardController;

    // ------------- 플레이어 상태 관련 변수 ----------- 
    private BaseState _currentState;    // 현재 상태
    // 플레이어 상태 변수
    public BaseState PlayerAState { get; private set; }
    public BaseState PlayerBState { get; private set; }

    // ------------- 게임 스탯 관련 변수 ----------- 
    private bool _isBlackPlayer;          // 흑돌 여부(false면 백돌)

    private int _currentTotalMoves = 0;   // 총 착수 수
    private int _myMoveCount = 0;         // 내 착수 수

    private float _totalMyThinkingTime;   // 이번 게임에서 내가 쓴 총 시간
    private float _testTimer;           // ***** 삭제 예정 *****  -> 테스트용 임시 시간 변수


    //생성자
    public GameLogic(GameType gameType, BoardController boardController, bool isBlackPlayer = true)
    {
        // 받아온 플레이어 정보와 보드 정보로 초기화
        _isBlackPlayer = isBlackPlayer;
        _boardController = boardController;

        // 보드 초기화
        _board = new PlayerType[BOARD_SIZE, BOARD_SIZE];

        // GameType에 따른 각 State 초기화 후 초기 상태(시작 턴) 세팅
        switch (gameType)
        {
            case GameType.SinglePlay:
                PlayerAState = isBlackPlayer ? new PlayerState(true) : new AIState(true);
                PlayerBState = isBlackPlayer ? new AIState(false) : new PlayerState(false);
                
                _currentGameType = gameType;
                SetState(PlayerAState);
                break;
            case GameType.DualPlay:
                PlayerAState = new PlayerState(true);
                PlayerBState = new PlayerState(false);
                
                _currentGameType = gameType;
                SetState(PlayerAState);
                break;
        }

        // '나'가 누구인지 초기화
        _me = isBlackPlayer ? PlayerType.Player1 : PlayerType.Player2;
    }

    #region ----- 턴 전환 -----

    // 턴 전환 시 호출 
    public void SetState(BaseState newState)
    {
        _currentState?.OnExit(this);
        _currentState = newState;

        _currentPlayer = newState == PlayerAState ? PlayerType.Player1 : PlayerType.Player2;
        _currentState.OnEnter(this);
        
        BoardController.ToggleXMarker(_currentPlayer); // 흑돌이면 x마커 보이게
        GameManager.Instance.SetGameTurn(_currentPlayer); // 턴 표시 UI에 전달
    }

    // 턴 변경
    public void ChangeGameState()
    {
        if (_currentState == PlayerAState)
        {
            SetState(PlayerBState);
        }
        else
        {
            SetState(PlayerAState);
        }
    }

    #endregion

    #region ----- 마커 표시 관련 ----- 

    // 마커 그리기
    public void DrawMarker(int index, PlayerType playerType)
    {
        _boardController.PlaceMarker(index, playerType);
    }

    // 착수 확정이면 마커 데이터 수정
    public void PlaceMarker(int boardIndex, PlayerType playerType)
    {
        row = boardIndex / BOARD_SIZE;
        col = boardIndex % BOARD_SIZE;

        _board[row, col] = playerType;
        PlaceXMarker();
        
        // 착수 확정 시에 총 착수 수 증가
        _currentTotalMoves++;

        // '나'의 턴일 시, 나의 착수 수(myMoveCount) 증가 및 걸린 시간을 '내'가 쓴 총 시간(myTurnTime)에 추가
        if (playerType == _me)
        {
            _myMoveCount++;
            _totalMyThinkingTime += _currentState.CurrentTimer;
        }
    }

    // 금수 자리 마커 표시
    public void PlaceXMarker()
    {
        PlayerType[,] tmpBoard = (PlayerType[,])_board.Clone();
        
        for (int i = 0; i < BOARD_SIZE * BOARD_SIZE; i++)
        {
            int r = i / BOARD_SIZE;
            int c = i % BOARD_SIZE;

            // 비어있지 않은 칸이라면 스킵
            if (tmpBoard[r, c] != PlayerType.None) continue;
            
            if (CheckGameProgress.IsRenjuViolate(PlayerType.Player1, tmpBoard, r, c))
            {
                _boardController.PlaceXMarker(i, true);
            }
            else
            {
                _boardController.PlaceXMarker(i, false);
            }
        }
    }
    
    // 마커 표시 지우기
    public void RevertMarker(int index)
    {
        row = index / BOARD_SIZE;
        col = index % BOARD_SIZE;

        if (_board[row, col] == PlayerType.None)
        {
            _boardController.ClearMarker(index);
        }
    }

    // 착수 가능 여부 확인 후, bool 반환
    public bool IsPlaceable(int index, PlayerType playerType = PlayerType.None)
    {
        var row = index / BOARD_SIZE;
        var col = index % BOARD_SIZE;

        PlayerType[,] tmpBoard = (PlayerType[,])_board.Clone();
        // 렌주룰에 위배되어 못 두는지 확인
        if (CheckGameProgress.IsRenjuViolate(playerType, tmpBoard, row, col))
        {
            // TODO : 못 놓는다는 UI 표시
            return false;
        }

        return _board[row, col] == PlayerType.None;
    }

    public void UpdateTick()
    {
        // 현재 상태(PlayerState 등)에게 시간을 계산하라고 전달
        _currentState?.OnUpdate(this);
    }

    #endregion

    #region ----- 게임 결과 처리 -----

    // 게임 결과 확인
    public GameResult CheckGameResult()
    {
        // 승리 여부 확인
        if (CheckGameProgress.CheckGameWin(_currentPlayer, _board, row, col, true))
            return _currentPlayer == _me ? GameResult.Win : GameResult.Lose;

        if (CheckGameProgress.CheckGameDraw(_currentTotalMoves))
            return GameResult.Draw;

        return GameResult.None;
    }

    // 게임오버 처리
    public void EndGame(GameResult gameResult)
    {
        if (gameResult == GameResult.None) return;

        // '나'의 승리 여부를 계산
        bool amIWinner = _me == PlayerType.Player1 ?
            gameResult == GameResult.Win :
            gameResult == GameResult.Lose;
        GameOver(amIWinner);

        // 결과 메시지를 ResultPanel 팝업에 전달
        string resultStr = "";
        switch (gameResult)
        {
            case GameResult.Win:
                resultStr = _currentGameType == GameType.SinglePlay ? "Player의 승리!" : "Player1의 승리";
                break;
            case GameResult.Lose:
                resultStr = _currentGameType == GameType.SinglePlay ? "AI의 승리!" : "Player2의 승리";
                break;
            case GameResult.Draw:
                resultStr = "무승부";
                break;
        }

        // 결과창 팝업 열기
        UIManager.Instance.OpenResultPanel(resultStr, ResetGame);
    }

    // 게임 스탯 정보를 담는 클래스 생성 후, StatManager에 전달
    public void GameOver(bool amIWinner)
    {
        global::GameResult result = new global::GameResult(
            amIWinner,          // 승리 여부
            _isBlackPlayer,          // 흑돌 여부
            _currentTotalMoves,      // 전체 착수 수 (변수)
            _myMoveCount,            // 내가 둔 수 (변수)
            _totalMyThinkingTime     // 내가 쓴 총 시간 (변수)
        );

        // StatManager에게 정보 전달
        StatManager.Instance.ProcessGameResult(result);
    }

    // 게임 초기화
    private void ResetGame()
    {
        // 현재 플레이어, 놓은 돌 위치 초기화
        _currentPlayer = PlayerType.Player1;
        row = -1; col = -1;
        // 스탯 관련 변수 초기화
        _currentTotalMoves = 0;
        _myMoveCount = 0;
        _totalMyThinkingTime = 0;
        // 보드 정보 및 마커 초기화
        BoardController.ResetBoard();
        Array.Clear(_board, 0, BOARD_SIZE * BOARD_SIZE);
    }

    #endregion
}
