using UnityEngine;

public class AchievementUI : MonoBehaviour
{
    //슬롯 연결 (Inspector에서 드래그)
    [SerializeField] private AchievementSlot slot_10Wins;
    [SerializeField] private AchievementSlot slot_20Wins;
    [SerializeField] private AchievementSlot slot_50Wins;
    
    [SerializeField] private AchievementSlot slot_Black30;
    [SerializeField] private AchievementSlot slot_White30;
    [SerializeField] private AchievementSlot slot_WinUnder20;
    [SerializeField] private AchievementSlot slot_WinUnder10;
    [SerializeField] private AchievementSlot slot_TimeUnder20;
    [SerializeField] private AchievementSlot slot_TimeUnder10;

    private void OnEnable()
    {
        UpdateAllSlots();
    }

    public void UpdateAllSlots()
    {
        if (StatManager.Instance == null || AchievementManager.Instance == null) return;

        StatManager stats = StatManager.Instance;
        AchievementManager ach = AchievementManager.Instance;

        // --- 1. 퍼센트 타입 (누적 승수) ---
        // Refresh(현재값, 목표값, 퍼센트여부_True)
        slot_10Wins.Refresh(stats.WinCount, 10, true);
        slot_20Wins.Refresh(stats.WinCount, 20, true);
        slot_50Wins.Refresh(stats.WinCount, 50, true);

        // --- 2. 0/1 타입 (조건 달성형) ---
        // (조건이 true면 1, 아니면 0), 목표는 1, 퍼센트여부_False
        
        // 흑 30수 이상 승리
        slot_Black30.Refresh(ach.Ach_BlackWinOver30 ? 1 : 0, 1, false);
        
        // 백 30수 이상 승리
        slot_White30.Refresh(ach.Ach_WhiteWinOver30 ? 1 : 0, 1, false);

        // 20수 내 승리
        slot_WinUnder20.Refresh(ach.Ach_WinUnder20 ? 1 : 0, 1, false);

        // 10수 내 승리
        slot_WinUnder10.Refresh(ach.Ach_WinUnder10 ? 1 : 0, 1, false);

        // 시간 제한 업적
        slot_TimeUnder20.Refresh(ach.Ach_AvgTimeUnder20 ? 1 : 0, 1, false);
        slot_TimeUnder10.Refresh(ach.Ach_AvgTimeUnder10 ? 1 : 0, 1, false);
    }
}