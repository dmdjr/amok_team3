using UnityEngine;
using static Constants;

/// <summary>
/// 역할 : 턴 전환, 마커 표시, 게임 결과 처리
/// </summary>
public class GameLogic : MonoBehaviour
{
    // 게임의 결과             진행중, 승리, 패배, 무승부
    public enum GameResult { None, Win, Lose, Draw }
    
    // 현재 상태
    //private BaseState _currentState;
    
    // 보드의 상태
    private PlayerType[,] _board;
    public PlayerType[,] Board => _board;
    
    // 블록 제어를 위한 블록 컨트롤러
    private BoardController _boardController;
    public BoardController BoardController => _boardController;
    
    // 결과 체크할 때 전달할 현재 놓을 Board 좌표
    private int row, col = -1;
    
    //생성자
    public GameLogic(BoardController boardController)
    {
        _boardController = boardController;

        _board = new PlayerType[BOARD_SIZE, BOARD_SIZE];
    }
    
    // 턴 전환 시 호출 
    // public void SetState(BaseState newState)
    // {
    //     _currentState?.OnExit(this);
    //     _currentState = newState;
    //     _currentState.OnEnter(this);
    // }
    
    // 마커에 누가 놓았는지 기록 및 BoardController에 마커 착수 명령
    
    public void DrawMarker(int index, PlayerType playerType)
    {
        _boardController.PlaceMarker(index, playerType);
    }
    
    public void PlaceMarker(int boardIndex, PlayerType playerType){
        var row = boardIndex / BOARD_SIZE;
        var col = boardIndex % BOARD_SIZE;
        
        _board[row, col] = playerType;
    }
    
    // public bool PlaceMarker(int boardIndex, PlayerType playerType)
    // {
    //     row = boardIndex / BOARD_SIZE;
    //     col = boardIndex % BOARD_SIZE;
    //     
    //     //렌주룰 체크
    //     if (playerType == PlayerType.Player2)
    //     {
    //         // 렌주룰에 위배되는지 확인, 위배는 true
    //         if (CheckGameProgress.CheckReuju(_board, row, col))
    //         {
    //             // TODO : 못 놓는다는 UI 표시
    //             return false;
    //         }
    //     }
    //     
    //     if (_board[row, col] != PlayerType.None)
    //         return false;
    //
    //     _boardController.PlaceMarker(boardIndex, playerType);
    //     _board[row, col] = playerType;
    //
    //     return true;
    // }
    
    public void RevertMarker(int index){
        var row = index / BOARD_SIZE;
        var col = index % BOARD_SIZE;

        if (_board[row, col] == PlayerType.None)
        {
            _boardController.ClearMarker(index);
        }
    }

    public bool isPlaceable(int index)
    {
        var row = index / BOARD_SIZE;
        var col = index % BOARD_SIZE;

        return _board[row, col] == PlayerType.None;
    }
    
    public void UpdateTick()
    {
        // 현재 상태(PlayerState 등)에게 시간을 계산하라고 전달
        // _currentState?.OnUpdate(this);
    } 
    
    // 턴 변경
    public void ChangeGameState()
    {
        // if (_currentState == playerAState)
        // {
        //     SetState(playerBState);
        // }
        // else
        // {
        //     SetState(playerAState);
        // }
    }

    // 게임 결과 확인
    private GameResult CheckGameResult()
    {
        // 승리 조건 확인 로직 구현
        if (CheckGameProgress.CheckGameWin(PlayerType.Player1, _board, row, col))
            return GameResult.Win;

        if (CheckGameProgress.CheckGameWin(PlayerType.Player2, _board, row, col))
            return GameResult.Lose;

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
}
