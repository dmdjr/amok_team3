using UnityEngine;

public class GamePanelController : MonoBehaviour
{
    public void OnClickSettingsButton()
    {
        // SettingsPanel
        UIManager.Instance.OpenSettingsPanel();
    }

    public void OnClickPlaceButton()
    {
        // 착수버튼
        // SoundManager.Instance.ClickButtonSound("착수 효과음 이름");
    }

    public void OnClickResignButton()
    {
        // 기권 -> 패배 팝업
        UIManager.Instance.OpenConfirmPanel("정말로 기권하시겠습니까?", () => 
        {
            UIManager.Instance.OpenResultPanel("패배...", () =>
            {
                // ResultPanelController의 보드 초기화
            }); 
        });
    }

    public void OnClickMainButton()
    {
        // 로비 버튼
        UIManager.Instance.OpenConfirmPanel("로비로 돌아가시겠습니까?", () => { UIManager.Instance.ChangeToMainScene(); });
    }

    public void OnClickExitGameButton()
    {
        UIManager.Instance.OpenConfirmPanel("게임을 종료하시겠습니까?", () => { Application.Quit(); });
    }
}
