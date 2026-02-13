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

    protected override void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        canvas = FindFirstObjectByType<Canvas>();
    }

    public void OpenSelectMarkerPanel() => OpenPanel<SelectMarkerPanelController>(selectMarkerPanel);
    public void OpenSettingsPanel() => OpenPanel<SettingsPanelController>(settingsPanel);
    public void OpenStatsPanel() => OpenPanel<StatsPanelController>(statsPanel);
    public void OpenAchievementsPanel() => OpenPanel<AchievementsPanelController>(achievementsPanel);
    public void OpenResultPanel() => OpenPanel<ResultPanelController>(resultPanel);
    public void OpenConfirmPanel() => OpenPanel<ConfirmPanelController>(confirmPanel);

    private void OpenPanel<T>(GameObject prefab) where T : PanelController
    {
        if (canvas == null) return;

        GameObject gameObject = Instantiate(prefab, canvas.transform);
        RectTransform rectTransform = gameObject.GetComponent<RectTransform>();

        if (gameObject.TryGetComponent<T>(out T controller))
        {
            controller.Show();
        }
    }
}