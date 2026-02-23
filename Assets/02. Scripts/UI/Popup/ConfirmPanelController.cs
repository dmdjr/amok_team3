using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmPanelController : PanelController
{
    // 확인 문구(text), 확인 버튼 (button)
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button confirmButton;

    public delegate void OnConfirmButtonClicked();
    private OnConfirmButtonClicked onConfirmButtonClicked;

    public void Show(string message, OnConfirmButtonClicked onConfirmButtonClicked = null)
    {
        messageText.text = message;
        this.onConfirmButtonClicked = onConfirmButtonClicked;
        base.Show();
    }

    public void OnClickConfirmButton()
    {
        Hide(() =>
        {
            onConfirmButtonClicked?.Invoke();
        });
    }
}
