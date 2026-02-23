using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : PanelController
{
    // 볼륨바
    [SerializeField] private Slider bgmVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    // 게임종료 버튼
    [SerializeField] private Button exitButton;

    private void Start()
    {
        bgmVolumeSlider.onValueChanged.AddListener(BgmSliderChanged);
        sfxVolumeSlider.onValueChanged.AddListener(SfxSliderChanged);
    }

    private void BgmSliderChanged(float value)
    {
        SoundManager.Instance.BgmVolume(value);
    }

    private void SfxSliderChanged(float value)
    {
        SoundManager.Instance.SfxVolume(value);
    }

    // 종료버튼 클릭시
    public void OnclickExitGameButton()
    {
        UIManager.Instance.OpenConfirmPanel("게임을 종료하시겠습니까?", () => { Application.Quit(); });
    }
}
