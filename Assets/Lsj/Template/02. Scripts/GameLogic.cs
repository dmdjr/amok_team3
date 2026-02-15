using UnityEngine;
using static Constants;

/// <summary>
/// 역할 : 턴 전환, 마커 표시, 게임 결과 처리
/// </summary>
public class GameLogic
{
    // 게임의 결과             진행중, 승리, 패배, 무승부
    public enum GameResult { None, Win, Lose, Draw }
    
    // 보드의 상태
    private PlayerType[,] _board;
    public PlayerType[,] Board => _board;
    
    // 블록 제어를 위한 블록 컨트롤러
    private BoardController _boardController;
    public BoardController BoardController => _boardController;
    
    // 현재 상태
    private BaseState _currentState;
    // 플레이어 상태 변수
    public BaseState playerAState;
    public BaseState playerBState;
    
    // 현재 플레이어
    private PlayerType _currentPlayer;
    // 결과 체크할 때 전달할 현재 놓을 Board 좌표
    private int row, col = -1;
    
    // 게임 스탯 관련 변수
    public bool isWin; // 승리 여부(false면 패배)
    public bool isBlack; // 흑돌 여부(false면 백돌)
    
    public int totalMoveCount = 0; // 총 착수 수 (예: 흑30 + 백 29 = 59수) -> 최단, 최장 대국 기록용
    public int myMoveCount = 0; // 내 착수 수 (평균 착수 횟수 기록용), 

    public float myTurnTime; // 이번 게임에서 내가 쓴 총 시간 (평균 턴 시간 기록용)
    // 테스트용 임시 시간 변수
    private float _testTimer;
    
    
    //생성자
    public GameLogic(GameType gameType, BoardController boardController)
    {
        _boardController = boardController;

        _board = new PlayerType[BOARD_SIZE, BOARD_SIZE];
        
        // GameType에 따른 State 초기화
        switch (gameType)
        {
            case GameType.SinglePlay:
                // 싱글 플레이어 모드 초기화
                playerAState = new PlayerState(true);
                playerBState = new AIState(false);
                
                // 초기 상태 설정 -> 플레이어A부터 시작
                SetState(playerAState);
                break;
            case GameType.DualPlay:
                // 듀얼 플레이어 모드 초기화
                playerAState = new PlayerState(true);
                playerBState = new PlayerState(false);
                
                // 초기 상태 설정 -> 플레이어A부터 시작
                SetState(playerAState);
                break;
        }
    }
    
    #region 턴 전환
    // 턴 전환 시 호출 
    public void SetState(BaseState newState)
    {
        _currentState?.OnExit(this);
        _currentState = newState;

        _currentPlayer = newState == playerAState ? PlayerType.Player1 : PlayerType.Player2;
        
        _currentState.OnEnter(this);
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
    #endregion
    
    #region 마커 표시 관련
    // 마커 그리기
    public void DrawMarker(int index, PlayerType playerType)
    {
        _boardController.PlaceMarker(index, playerType);
    }
    
    // 착수 확정이면 마커 데이터 수정
    public void PlaceMarker(int boardIndex, PlayerType playerType){
        row = boardIndex / BOARD_SIZE;
        col = boardIndex % BOARD_SIZE;
        
        _board[row, col] = playerType;
        
        // 착수 확정 시에 총 착수 수 증가
        totalMoveCount++;
        // '나'의 턴일 시, 나의 착수 수(myMoveCount) 증가 및 걸린 시간을 '내'가 쓴 총 시간(myTurnTime)에 추가
        if (playerType == PlayerType.Player1)
        {
            myMoveCount++;
            
            // TODO : BaseState로부터 currentTimer를 받아와서 시간을 더해야 함.
            myTurnTime += _testTimer;
        }
    }
    
    public bool TestPlaceMarker(int boardIndex, PlayerType playerType)
    {
        row = boardIndex / BOARD_SIZE;
        col = boardIndex % BOARD_SIZE;
        
        // 렌주룰에 위배되는지 확인, 위배는 true
        if (CheckGameProgress.CheckRenjuViolate(playerType, _board, row, col)) 
        {
            // TODO : 못 놓는다는 UI 표시
            return false;
        }
        
        if (_board[row, col] != PlayerType.None)
            return false;
    
        _boardController.PlaceMarker(boardIndex, playerType);
        _board[row, col] = playerType;
    
        return true;
    }
    
    // 마커 표시 지우기
    public void RevertMarker(int index){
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

        // 렌주룰에 위배되는지 확인, 위배는 true
        if (CheckGameProgress.CheckRenjuViolate(playerType, _board, row, col)) 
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
    
    #region 게임 결과 처리 
    // 게임 결과 확인
    public GameResult CheckGameResult()
    {
        // 승리 조건 확인 로직 구현
        if (CheckGameProgress.CheckGameWin(_currentPlayer, _board, row, col, true))
        {
            // '나'를 플레이어1(흑돌)이라고 가정하여 승리 여부와 흑돌 여부를 설정
            isWin = _currentPlayer == PlayerType.Player1 ? true : false;
            isBlack = isWin;
            
            return _currentPlayer == PlayerType.Player1 ? GameResult.Win : GameResult.Lose;
        }

        if (CheckGameProgress.CheckGameDraw(_board, row, col))
            return GameResult.Draw;
        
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
    }
    #endregion
}
