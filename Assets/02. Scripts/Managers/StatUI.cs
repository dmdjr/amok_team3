using UnityEngine;
using TMPro;
using System;

public class StatUI : MonoBehaviour
{
    // 기본 통계 텍스트
    [SerializeField] private TMP_Text txt_TotalRecord; // "0전 0승 0패"
    [SerializeField] private TMP_Text txt_BlackRate;   // "흑 승률: 00%"
    [SerializeField] private TMP_Text txt_WhiteRate;   // "백 승률: 00%"

    // 상세 통계 텍스트
    [SerializeField] private TMP_Text txt_AvgMove;     // "평균 착수: 00수"
    [SerializeField] private TMP_Text txt_AvgTime;     // "평균 시간: 00초"
    [SerializeField] private TMP_Text txt_BestRecord;  // "최장/최단 대국"
    [SerializeField] private TMP_Text txt_BestTimeRecord; // "최장/최단 대국 기록"

    private void OnEnable()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        // 1. 매니저가 없으면 에러 방지
        if (StatManager.Instance == null) return;

        StatManager stats = StatManager.Instance;

        // 2. 기본 전적 표시
        int total = stats.WinCount + stats.LoseCount;
        txt_TotalRecord.text = $"{total}전 {stats.WinCount}승 {stats.LoseCount}패";

        // 3. 승률 표시 
        txt_BlackRate.text = $"흑 승률: {stats.GetBlackWinRate():F1}%";
        txt_WhiteRate.text = $"백 승률: {stats.GetWhiteWinRate():F1}%";

        // 4. 평균 데이터 표시
        txt_AvgMove.text = $"평균 착수: {stats.GetAvgMoveCount():F1}수";
        txt_AvgTime.text = $"평균 시간: {stats.GetAvgTurnTime():F1}초";

        // 5. 기록 표시
        txt_BestRecord.text = $"최장: {stats.MaxMovesRecord}수 / 최단: {stats.MinMovesRecord}수";
    }
}