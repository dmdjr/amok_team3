using UnityEngine;
using static Constants;

public class MainPanelController : MonoBehaviour
{
    public void OnClickSinglePlayButton()
    {
        // SelectMarker, 싱글플레이 타입
        UIManager.Instance.OpenSelectMarkerPanel(GameType.SinglePlay);
    }

    public void OnClickLocalPlayButton()
    {
        // SelectMarker, 듀얼플레이 타입
        UIManager.Instance.OpenSelectMarkerPanel(GameType.DualPlay);
    }

    public void OnClickSettingsButton()
    {
        // SettingsPanel
        UIManager.Instance.OpenSettingsPanel();
    }

    public void OnClickStatsButton()
    {
        // StatsPanel
        UIManager.Instance.OpenStatsPanel();
    }

    public void OnClickAchievementsButton()
    {
        // Achievements
        UIManager.Instance.OpenAchievementsPanel();
    }

    public void OnClickExitGameButton()
    {
        // Exit Game
        UIManager.Instance.OpenConfirmPanel("게임을 종료하시겠습니까?", () => { Application.Quit(); });
    }
}
