using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Constants;

public class GameManager : MonoBehaviour
{
    // 임시
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private GameType _gameType = GameType.DualPlay;
    public static GameManager Instance { get; private set; }
    [SerializeField] private Button placeButton;
    public Action onPlaceButtonClicked;

    private Canvas _canvas;
    
    private GameLogic _gameLogic;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (placeButton != null)
        {
            placeButton.onClick.AddListener(PlaceButtonClicked);
        }
    }

    private void Start()
    {
        _canvas = FindFirstObjectByType<Canvas>();
        
        var boardController = FindFirstObjectByType<BoardController>();
        if (boardController != null)
        {
            boardController.InitBoard();
            // CreateBoard(boardController);   
            _gameLogic = new GameLogic(_gameType, boardController);
        }
        
        // GamePanelController 참조 가져오기
        // _gamePanelController = FindFirstObjectByType<GamePanelController>();
    }

    private void Update()
    {
        // 매 프레임마다 현재 상태의 타이머 업데이트
        _gameLogic?.UpdateTick();
    }
   
    // Game O/X UI 업데이트
    public void SetGameTurn(Constants.PlayerType playerTurnType)
    {
        // _gamePanelController.SetPlayerTurnPanel(playerTurnType);
    }

    // 시간 UI 업데이트
    public void SetTimeUI(float timeRemaining)
    {
        timeText.text = $"00:{timeRemaining:00.00}";
    }

    private void PlaceButtonClicked()
    {
        onPlaceButtonClicked?.Invoke();
    }

    // public void CreateBoard(BoardController boardController)
    // {
    //     boardController.board = new Board[BOARD_SIZE * BOARD_SIZE];
    //     for (int i = 0; i < BOARD_SIZE; i++)
    //     {
    //         for (int j = 0; j < BOARD_SIZE; j++)
    //         {
    //             int index = i * BOARD_SIZE + j;
    //             boardController.board[index] = new Board(j, -i);
    //         }
    //     }
    // }
}