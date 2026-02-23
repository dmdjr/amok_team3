using TMPro;
using UnityEngine;

public class StatUI : MonoBehaviour
{
    // 1. 전적
    [SerializeField] private TMP_Text txt_TotalRecord; // "전적: 0전 0승 0패"

    // 2. 흑/백 승률 상세
    [SerializeField] private TMP_Text txt_BlackRate;   // "흑 승률: 0승 0패 0%"
    [SerializeField] private TMP_Text txt_WhiteRate;   // "백 승률: 0승 0패 0%"

    // 3. 평균 데이터
    [SerializeField] private TMP_Text txt_AvgMove;     // "평균 착수 횟수: 0수"
    [SerializeField] private TMP_Text txt_AvgTime;     // "평균 턴 시간: 0초"

    // 4. 최단/최장 기록
    [SerializeField] private TMP_Text txt_MinMoves;    // "최단 대국 기록: 0수"
    [SerializeField] private TMP_Text txt_MaxMoves;    // "최장 대국 기록: 0수"

    private void OnEnable()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (StatManager.Instance == null)
        {
            Debug.LogError("StatManager가 아직 할당되지 않음");
            return;
        }
        StatManager stats = StatManager.Instance;

        // 1. 전체 전적 (기존 로직 유지)
        int totalGames = stats.WinCount + stats.LoseCount;
        txt_TotalRecord.text = $"전적: {totalGames}전 {stats.WinCount}승 {stats.LoseCount}패";


        // 2. 흑 승률 상세 (승, 패, 퍼센트 계산)
        int blackWins = stats.BlackWinCount;
        int blackLoses = stats.BlackGameCount - stats.BlackWinCount; // 흑 패배 = 흑 전체 판수 - 흑 승리
        float blackRate = stats.GetBlackWinRate();

        txt_BlackRate.text = $"흑 승률: {blackWins}승 {blackLoses}패 {blackRate:F0}%";


        // 3. 백 승률 상세
        int whiteWins = stats.WhiteWinCount;
        int whiteLoses = stats.WhiteGameCount - stats.WhiteWinCount; // 백 패배 = 백 전체 판수 - 백 승리
        float whiteRate = stats.GetWhiteWinRate();

        txt_WhiteRate.text = $"백 승률: {whiteWins}승 {whiteLoses}패 {whiteRate:F0}%";


        // 4. 평균 데이터
        txt_AvgMove.text = $"평균 착수 횟수: {stats.GetAvgMoveCount():F0}수";
        txt_AvgTime.text = $"평균 턴 시간: {stats.GetAvgTurnTime():F1}초";


        // 5. 최단/최장 기록 
        // 기록이 0이면(아직 판 수 없음) 0으로 표시, 아니면 기록 표시
        int minRecord = (stats.MinMovesRecord == 0) ? 0 : stats.MinMovesRecord;

        txt_MinMoves.text = $"최단 대국 기록: {minRecord}수";
        txt_MaxMoves.text = $"최장 대국 기록: {stats.MaxMovesRecord}수";
    }
}