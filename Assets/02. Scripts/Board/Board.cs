using UnityEngine;
using UnityEngine.EventSystems;

public class Board : MonoBehaviour
{
    [Header("흑백 돌 표시용")]
    [SerializeField] private Sprite whiteSprite;
    [SerializeField] private Sprite blackSprite;
    [SerializeField] private SpriteRenderer markerSpriteRenderer;
    
    [Header("X 표시용")]
    [SerializeField] private Sprite xSprite;
    [SerializeField] private SpriteRenderer xMarkerSpriteRenderer;

    public enum MarkerType { None, Black, White, X }
    // 보드의 번호
    private int _blockIndex;
    public int BlockIndex { get; private set; }
    
    // 눌릴 시 BoardController의 onBlockClicked가 작동되게 등록할 delegate
    public delegate void OnBoardClicked(int index);
    private OnBoardClicked _onBoardClicked;

    public void InitMarker(int blockIndex, OnBoardClicked onBoardClicked)
    {
        _blockIndex = blockIndex;
        SetMarker(MarkerType.None);

        // on
        _onBoardClicked = onBoardClicked;
    }

    // 마커 설정 (착수 및 지우기)
    public void SetMarker(MarkerType markerType)
    {
        switch (markerType)
        {
            case MarkerType.None:
                markerSpriteRenderer.sprite = null;
                break;
            case MarkerType.Black:
                markerSpriteRenderer.sprite = blackSprite;
                break;
            case MarkerType.White:
                markerSpriteRenderer.sprite = whiteSprite;
                break;
        }
    }
    
    // X 마커 설정
    public void SetXMarker(MarkerType markerType)
    {
        switch (markerType)
        {
            case MarkerType.None:
                xMarkerSpriteRenderer.sprite = null;
                break;
            case MarkerType.X:
                xMarkerSpriteRenderer.sprite = xSprite;
                break;
        }
    }
    
    // x 마커 안보이게
    public void ToggleXMarker(bool isOn)
    {
        xMarkerSpriteRenderer.enabled = isOn;
    }

    // 마우스로 클릭 시
    public void OnMouseUpAsButton()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        _onBoardClicked?.Invoke(_blockIndex);
    }
}
