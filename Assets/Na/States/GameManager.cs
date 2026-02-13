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
    [SerializeField] private Button confirmButton;
    public Action onPlaceButtonClicked;

    // 캔버스
    private Canvas _canvas;
    
    // Game Logic
    private GameLogic _gameLogic;

    // 게임의 종류 (싱글, 듀얼)
    // private GameType _gameType;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        confirmButton.onClick.AddListener(ConfirmButtonClicked);
    }

    private void Start()
    {
        _canvas = FindFirstObjectByType<Canvas>();
        var boardController = FindFirstObjectByType<BoardController>();
        if (boardController != null)
        {
            boardController.InitBoard();
        }

        // GamePanelController 참조 가져오기
        // _gamePanelController = FindFirstObjectByType<GamePanelController>();
        // Game Logic 생성
        // _gameLogic = new GameLogic(_gameType, boardController);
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

    private void ConfirmButtonClicked()
    {
        onPlaceButtonClicked?.Invoke();
    }
}