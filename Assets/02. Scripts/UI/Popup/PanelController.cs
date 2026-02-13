using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PanelController : MonoBehaviour
{
    // 팝업 UI의 생성과 파괴 기능 구현, 자식 클래스에 상속

    [SerializeField] private RectTransform panelTransform;
    [SerializeField] private GameObject closeButton;

    public delegate void PanelControllerHideDelegate();

    private CanvasGroup canvasGroup;

    private float durationTime = 0.2f;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    // 팝업 표시
    public void Show()
    {
        StopAllCoroutines();
        StartCoroutine(AnimateShow());
    }

    // 팝업 숨기기
    public void Hide(PanelControllerHideDelegate onComplete = null)
    {
        StopAllCoroutines();
        StartCoroutine(AnimateHide(onComplete));
    }

    // 팝업 표시 애니메이션
    private IEnumerator AnimateShow()
    {
        canvasGroup.alpha = 0;
        panelTransform.localScale = Vector3.zero;

        float time = 0;
        while (time < durationTime)
        {
            time += Time.deltaTime;
            float percent = time / durationTime;

            canvasGroup.alpha = percent;
            panelTransform.localScale = Vector3.one * percent;
            yield return null;
        }

        canvasGroup.alpha = 1;
        panelTransform.localScale = Vector3.one;
    }

    // 팝업 숨기기 애니메이션
    private IEnumerator AnimateHide(PanelControllerHideDelegate onComplete)
    {
        float time = 0f;
        while (time < durationTime)
        {
            time += Time.deltaTime;
            float percent = 1f - (time / durationTime);

            canvasGroup.alpha = percent;
            panelTransform.localScale = Vector3.one * percent;
            yield return null;
        }

        onComplete?.Invoke();
        Destroy(gameObject);
    }

    // x 버튼 클릭시
    public void OnClickCloseButton()
    {
        Hide();
    }
}