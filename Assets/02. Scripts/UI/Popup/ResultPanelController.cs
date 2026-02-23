using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultPanelController : PanelController
{
    // 결과 문구(text), 다시하기 버튼, 로비 버튼
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button replayButton;
    [SerializeField] private Button mainButton;

    public delegate void OnReplayButtonClicked();
    private OnReplayButtonClicked onReplayButtonClicked;

    public void Show(string resultMessage, OnReplayButtonClicked replay)
    {
        // 게임 결과에 따른 Text받기
        resultText.text = resultMessage;
        onReplayButtonClicked = replay;
        base.Show();
    }

    public void OnClickReplayButton()
    {
        // 보드 초기화
        Hide(() =>
        {
            if (onReplayButtonClicked != null)
            {
                onReplayButtonClicked.Invoke();

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.StartGame();
                }
            }
        });
    }

    public void OnClickMainButton()
    {
        Hide(() =>
        {
            UIManager.Instance.ChangeToMainScene();
        });
    }
}
