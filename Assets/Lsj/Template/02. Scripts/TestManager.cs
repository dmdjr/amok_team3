using UnityEngine;
using static Constants;

/// <summary>
/// 테스트용 매니저
/// 플레이어타입을 전달하거나 
/// </summary>
public class TestManager : MonoBehaviour
{
    public PlayerType playerType = PlayerType.Player1;
    private GameLogic _gameLogic;

    private void Start()
    {
        var boardController = FindAnyObjectByType<BoardController>();
        // Game Logic 생성
        _gameLogic = new GameLogic(boardController);
        
        _gameLogic.BoardController.onBlockClicked += OnClickMarker;
    }

    private void OnClickMarker(int index)
    {
        _gameLogic.PlaceMarker(index, playerType);
        _gameLogic.CheckGameResult();
        playerType = playerType == PlayerType.Player1 ? PlayerType.Player2 : PlayerType.Player1;
    }
}
