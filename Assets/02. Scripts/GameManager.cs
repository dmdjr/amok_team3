using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using UnityEngine.UI;
using static Constants;

public class GameManager : MonoBehaviour
{
    // 임시
    [SerializeField] private TextMeshProUGUI timeText;
    
    public static GameManager Instance { get; private set; }
    [SerializeField] private Button placeButton;
    public Action onPlaceButtonClicked;
 
    private GameLogic _gameLogic;
    private GameType _gameType;
    private MarkerColor _playerMarkerColor;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (placeButton != null)
        {
            placeButton.onClick.AddListener(PlaceButtonClicked);
        }
    }

    private void Start()
    {
        // _gamePanelController = FindFirstObjectByType<GamePanelController>();
        StartGame();
    }

    private void Update()
    {
        // 매 프레임마다 현재 상태의 타이머 업데이트
        _gameLogic?.UpdateTick();
    }

    // 게임 시작 시 필요한 초기화 로직
    public void StartGame()
    {
        _gameType = UIManager.Instance._gameType; 
        _playerMarkerColor = UIManager.Instance._markerColor; 
        var isFirstPlayer = _playerMarkerColor == MarkerColor.Black;

        var boardController = FindFirstObjectByType<BoardController>();
        if (boardController != null)
        {
            boardController.InitBoard();
            _gameLogic = new GameLogic(_gameType, boardController, isFirstPlayer);
        }
    }

    // Game O/X UI 업데이트
    public void SetGameTurn(PlayerType playerTurnType)
    {
        // _gameLogic._currentPlayer = playerTurnType;
        // _gamePanelController.SetPlayerTurnPanel(playerTurnType);
    }

    // 시간 UI 업데이트
    public void SetTimeUI(float timeRemaining)
    {
        timeText.text = $"{timeRemaining:00}";
    }

    private void PlaceButtonClicked()
    {
        onPlaceButtonClicked?.Invoke();
    }
}