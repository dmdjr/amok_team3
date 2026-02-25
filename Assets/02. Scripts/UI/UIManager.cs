using UnityEngine;
using UnityEngine.SceneManagement;
using static Constants;

public class UIManager : UISingleton<UIManager>
{
    [SerializeField] private GameObject selectMarkerPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject statsPanel;
    [SerializeField] private GameObject achievementsPanel;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private GameObject confirmPanel;

    private Canvas canvas;

    public GameType _gameType;
    public MarkerColor _markerColor;

    protected override void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        // Scene 변경시 canvas 찾기
        canvas = FindFirstObjectByType<Canvas>();
    }

    // 버튼 클릭시 프리팹 열기
    public void OpenSettingsPanel() => OpenPanel<SettingsPanelController>(settingsPanel);
    public void OpenStatsPanel() => OpenPanel<StatsPanelController>(statsPanel);
    public void OpenAchievementsPanel() => OpenPanel<AchievementsPanelController>(achievementsPanel);

    private T OpenPanel<T>(GameObject prefab) where T : PanelController
    {
        if (canvas == null) return null;

        PlayButtonSFX();

        GameObject gameObject = Instantiate(prefab, canvas.transform);
        RectTransform rectTransform = gameObject.GetComponent<RectTransform>();

        if (gameObject.TryGetComponent<T>(out T controller))
        {
            controller.Show();
            return controller;
        }
        return null;
    }

    // AI, 2인 대국 버튼 클릭시
    public void OpenSelectMarkerPanel(GameType gameType)
    {
        var controller = OpenPanel<SelectMarkerPanelController>(selectMarkerPanel);
        controller?.Init(gameType);
    }

    // 확인 팝업창
    public void OpenConfirmPanel(string message, ConfirmPanelController.OnConfirmButtonClicked onConfirmButtonClicked = null)
    {
        var controller = OpenPanel<ConfirmPanelController>(confirmPanel);
        controller?.Show(message, onConfirmButtonClicked);
    }

    // 결과 확인창
    public void OpenResultPanel(string message, ResultPanelController.OnReplayButtonClicked replay)
    {
        var controller = OpenPanel<ResultPanelController>(resultPanel);
        controller?.Show(message, replay);
    }

    // 게임씬 이동
    public void ChangeToGameScene(GameType gameType, MarkerColor markerColor)
    {
        _gameType = gameType;
        _markerColor = markerColor;
        SceneManager.LoadScene("01. Game");
    }

    // 메인씬 이동
    public void ChangeToMainScene()
    {
        SceneManager.LoadScene("00. Main");
    }

    public void PlayButtonSFX()
    {
        SoundManager.Instance.PlaySFX(SoundManager.SoundType.Button);
    }
}
