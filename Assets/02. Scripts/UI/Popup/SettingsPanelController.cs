using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : PanelController
{
    // 배경음, 효과음(Slider), 게임종료(buton)
    [SerializeField] private Button exitButton;

    public void OnclickExitGameButton()
    {
        UIManager.Instance.OpenConfirmPanel("게임을 종료하시겠습니까?", () => { Application.Quit(); });
    }
}
