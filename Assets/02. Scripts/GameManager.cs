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
 
    private GameLogic _gameLogic;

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
        var boardController = FindFirstObjectByType<BoardController>();
        if (boardController != null)
        {
            boardController.InitBoard();
            _gameLogic = new GameLogic(_gameType, boardController);
        }

        // _gamePanelController = FindFirstObjectByType<GamePanelController>();
    }

    private void Update()
    {
        // 매 프레임마다 현재 상태의 타이머 업데이트
        _gameLogic?.UpdateTick();
    }

    // Game O/X UI 업데이트
    public void SetGameTurn(PlayerType playerTurnType)
    {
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