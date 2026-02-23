using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePanelController : MonoBehaviour
{
    [SerializeField] private Image playerMarkerImage;
    [SerializeField] private Image enemyMarkerImage;

    [SerializeField] private TMP_Text enemyText;

    [SerializeField] private Sprite blackStone;
    [SerializeField] private Sprite whiteStone;

    private void Start()
    {
        InitTopUI(UIManager.Instance._gameType, UIManager.Instance._markerColor);
    }

    // 선택된 돌의 색, 게임타입 받기
    public void InitTopUI(Constants.GameType gameType, MarkerColor selectedMarker)
    {
        playerMarkerImage.sprite = (selectedMarker == MarkerColor.Black) ? blackStone : whiteStone;

        enemyText.text = (gameType == Constants.GameType.SinglePlay) ? "AI" : "플레이어2";
        enemyMarkerImage.sprite = (selectedMarker == MarkerColor.Black) ? whiteStone : blackStone;
    }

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
}