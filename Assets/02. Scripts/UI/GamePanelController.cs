using TMPro;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using UnityEngine.UI;
using static Constants;

public class GamePanelController : MonoBehaviour
{
    [SerializeField] private Image playerMarkerImage;
    [SerializeField] private Image enemyMarkerImage;

    [SerializeField] private TMP_Text playerText;
    [SerializeField] private TMP_Text enemyText;

    [SerializeField] private Sprite blackStone;
    [SerializeField] private Sprite whiteStone;

    [SerializeField] private Color turnColor = Color.yellow;
    [SerializeField] private Color waitColor = Color.white;

    private void Start()
    {
        InitTopUI(UIManager.Instance._gameType, UIManager.Instance._markerColor);
    }

    // 선택된 돌의 색, 게임타입 받기
    public void InitTopUI(Constants.GameType gameType, MarkerColor selectedMarker)
    {
        playerText.text = (gameType == Constants.GameType.SinglePlay) ? "플레이어" : "플레이어1";
        playerMarkerImage.sprite = (selectedMarker == MarkerColor.Black) ? blackStone : whiteStone;

        enemyText.text = (gameType == Constants.GameType.SinglePlay) ? "AI" : "플레이어2";
        enemyMarkerImage.sprite = (selectedMarker == MarkerColor.Black) ? whiteStone : blackStone;

    }

    // 턴에 따른 색 변경
    public void TurnUI(Constants.PlayerType playerTurnType)
    {
        MarkerColor currentTurnColor = (playerTurnType == PlayerType.Player1) ? MarkerColor.Black : MarkerColor.White;

        bool isTurn = (currentTurnColor == UIManager.Instance._markerColor);

        playerText.color = isTurn ? turnColor : waitColor;
        enemyText.color = isTurn ? waitColor : turnColor;
    }

    public void OnClickSettingsButton()
    {
        // SettingsPanel
        UIManager.Instance.OpenSettingsPanel();
    }

    public void OnClickPlaceButton()
    {
        // 착수버튼
        SoundManager.Instance.PlaySFX(SoundManager.SoundType.Place);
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
        // Exit Game
        UIManager.Instance.OpenConfirmPanel("게임을 종료하시겠습니까?", () => { Application.Quit(); });
    }
}
