using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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

    private void Start()
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
        {
            if (button.gameObject == closeButton)
                continue;
            button.onClick.AddListener(ClickButtonSound);
        }
    }

    // esc와 우클릭으로 팝업을 닫는 기능
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
            OnClickCloseButton();
    }

    // 팝업 표시
    public virtual void Show()
    {
        StopAllCoroutines();
        StartCoroutine(AnimateShow());

        // 시간 멈추기
        Time.timeScale = 0f;
    }

    // 팝업 숨기기
    public void Hide(PanelControllerHideDelegate onComplete = null)
    {
        // 시간 흐르게
        Time.timeScale = 1f;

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
            time += Time.unscaledDeltaTime;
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
            time += Time.unscaledDeltaTime;
            float percent = 1f - (time / durationTime);

            canvasGroup.alpha = percent;
            panelTransform.localScale = Vector3.one * percent;
            yield return null;
        }

        onComplete?.Invoke();
        Destroy(gameObject);
    }

    public void ClickButtonSound()
    {
        SoundManager.Instance.PlaySFX(SoundManager.SoundType.Button);
    }

    // x 버튼 클릭시
    public void OnClickCloseButton()
    {
        // 팝업 닫기 효과음
        SoundManager.Instance.PlaySFX(SoundManager.SoundType.Close);
        Hide();
    }
}
