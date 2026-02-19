using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AchievementSlot : MonoBehaviour
{
    //UI 컴포넌트 연결
    [SerializeField] private TMP_Text txt_Title;       // 제목 (예: 등용문)
    [SerializeField] private TMP_Text txt_Desc;        // 설명 (예: 10승 달성하기)
    [SerializeField] private Image img_ProgressBar;    // 게이지 바 (Filled 타입이어야 함)
    [SerializeField] private TMP_Text txt_Progress;    // 진행도 텍스트 (100% or 0/1)
    
    //아이콘 설정 
    [SerializeField] private Image img_Icon;           // 아이콘 이미지 컴포넌트
    [SerializeField] private Sprite icon_Locked;       // 잠긴 아이콘 (회색)
    [SerializeField] private Sprite icon_Unlocked;     // 달성 아이콘 (컬러)
    
    

    // 외부에서 값만 던져주면 알아서 UI를 바꿈
    // isPercent: true면 "50%", false면 "0/1" 로 표시
    public void Refresh(int currentVal, int maxVal, bool isPercent)
    {
        // 1. 진행률 계산 (0.0 ~ 1.0)
        float progress = Mathf.Clamp01((float)currentVal / maxVal);
        
        // 2. 게이지 바 채우기
        img_ProgressBar.fillAmount = progress;

        // 3. 텍스트 표시 방식 분기 (퍼센트 vs 개수)
        if (isPercent)
        {
            txt_Progress.text = $"{(progress * 100):F0}%"; // 소수점 없이 (예: 50%)
        }
        else
        {
            // 30수 승리 같은 건 maxVal이 1이니까 "0/1" or "1/1"
            txt_Progress.text = $"{currentVal}/{maxVal}";
        }

        // 4. 달성 여부에 따른 디자인 변경
        bool isCompleted = (currentVal >= maxVal);

        if (isCompleted)
        {
            img_Icon.sprite = icon_Unlocked;   // 컬러 아이콘
        }
        else
        {
            img_Icon.sprite = icon_Locked;     // 회색 아이콘
        }
    }
}