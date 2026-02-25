using UnityEngine;
using UnityEngine.EventSystems;

public class Board : MonoBehaviour
{
    [SerializeField] private Sprite whiteSprite;
    [SerializeField] private Sprite blackSprite;
    [SerializeField] private Sprite xSprite;
    [SerializeField] private SpriteRenderer markerSpriteRenderer;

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
            case MarkerType.X:
                markerSpriteRenderer.sprite = xSprite;
                break;
        }
    }

    // 마우스로 클릭 시
    public void OnMouseUpAsButton()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        _onBoardClicked?.Invoke(_blockIndex);
    }
}
