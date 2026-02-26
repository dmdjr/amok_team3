using UnityEngine;
using UnityEngine.UI;
using static Constants;

public enum MarkerColor { None, Black, White }

public class SelectMarkerPanelController : PanelController
{

    [SerializeField] private Button blackButton; // 선공
    [SerializeField] private Button whiteButton; // 후공

    private MarkerColor selectedMarker;
    private GameType gameType;

    public void Init(GameType type)
    {
        gameType = type;
    }

    // 흑돌 선택
    public void OnClickSelectBlack()
    {
        selectedMarker = MarkerColor.Black;
        SelectedColor();
    }

    // 백돌 선택
    public void OnClickSelectWhite()
    {
        selectedMarker = MarkerColor.White;
        SelectedColor();
    }

    // 색 변경
    public void SelectedColor()
    {
        blackButton.image.color = new Color32(200, 200, 200, 255);
        whiteButton.image.color = new Color32(200, 200, 200, 255);

        if (selectedMarker == MarkerColor.Black)
        {
            blackButton.image.color = Color.yellow;
        }
        else if (selectedMarker == MarkerColor.White)
        {
            whiteButton.image.color = Color.yellow;
        }
    }

    public void OnClickConfirmButton()
    {
        if (selectedMarker == MarkerColor.None)
        {
            Debug.Log("공격 순서를 선택해주세요");
            return;
        }

        Hide();
        UIManager.Instance.ChangeToGameScene(gameType, selectedMarker);
    }
}
