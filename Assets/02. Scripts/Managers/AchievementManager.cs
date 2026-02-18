using UnityEngine;

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance;

    // --- [업적 목록] ---
    public bool Ach_10Wins { get; private set; } // 누적 10승
    public bool Ach_20Wins { get; private set; } // 누적 20승
    public bool Ach_50Wins { get; private set; } // 누적 50승
    
    public bool Ach_BlackWinOver30 { get; private set; } // 흑 30수 이상 승리
    public bool Ach_WhiteWinOver30 { get; private set; } // 백 30수 이상 승리
    
    public bool Ach_WinUnder20 { get; private set; }     // 20수 내 승리
    public bool Ach_WinUnder10 { get; private set; }     // 10수 내 승리
    
    public bool Ach_AvgTimeUnder20 { get; private set; } // 평균 턴 20초 이내
    public bool Ach_AvgTimeUnder10 { get; private set; } // 평균 턴 10초 이내

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadData();
        }
        else Destroy(gameObject);
    }

    // StatManager에서 호출해줌
    public void CheckAchievements(GameResult result)
    {
        bool isUpdated = false;
        StatManager stats = StatManager.Instance; // 누적 통계 참고용

        // ------------------------------------------------
        // 1. 누적 데이터 기반 업적 (StatManager 참고)
        // ------------------------------------------------
        if (!Ach_10Wins && stats.WinCount >= 10) { Ach_10Wins = true; isUpdated = true; }
        if (!Ach_20Wins && stats.WinCount >= 20) { Ach_20Wins = true; isUpdated = true; }
        if (!Ach_50Wins && stats.WinCount >= 50) { Ach_50Wins = true; isUpdated = true; }

        // ------------------------------------------------
        // 2. 단판 데이터 기반 업적 (GameResult 참고)
        // ------------------------------------------------
        
        // "승리했을 때만" 체크하는 조건들
        if (result.isWin)
        {
            // 흑 + 30수 이상 (totalMoveCount 기준)
            if (!Ach_BlackWinOver30 && result.isBlack && result.totalMoveCount >= 30)
            {
                Ach_BlackWinOver30 = true; isUpdated = true;
            }

            // 백 + 30수 이상
            if (!Ach_WhiteWinOver30 && !result.isBlack && result.totalMoveCount >= 30)
            {
                Ach_WhiteWinOver30 = true; isUpdated = true;
            }

            // 20수 이내 승리
            if (!Ach_WinUnder20 && result.totalMoveCount <= 20)
            {
                Ach_WinUnder20 = true; isUpdated = true;
            }

            // 10수 이내 승리
            if (!Ach_WinUnder10 && result.totalMoveCount <= 10)
            {
                Ach_WinUnder10 = true; isUpdated = true;
            }
        }

        // ------------------------------------------------
        // 3. 퍼포먼스 업적 (승패 상관없이 이번 판 기록)
        // ------------------------------------------------
        
        // 이번 판의 평균 턴 시간 계산 (내 총 시간 / 내 착수 수)
        float currentAvgTime = 0f;
        if (result.myMoveCount > 0) 
            currentAvgTime = result.myTurnTime / result.myMoveCount;

        if (!Ach_AvgTimeUnder20 && currentAvgTime <= 20f && result.myMoveCount >= 5) // 최소 5수는 둬야 인정
        {
            Ach_AvgTimeUnder20 = true; isUpdated = true;
        }

        if (!Ach_AvgTimeUnder10 && currentAvgTime <= 10f && result.myMoveCount >= 5)
        {
            Ach_AvgTimeUnder10 = true; isUpdated = true;
        }

        if (isUpdated) SaveData();
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt("Ach_10Wins", Ach_10Wins ? 1 : 0);
        PlayerPrefs.SetInt("Ach_20Wins", Ach_20Wins ? 1 : 0);
        PlayerPrefs.SetInt("Ach_50Wins", Ach_50Wins ? 1 : 0);
        PlayerPrefs.SetInt("Ach_BlackWinOver30", Ach_BlackWinOver30 ? 1 : 0);
        PlayerPrefs.SetInt("Ach_WhiteWinOver30", Ach_WhiteWinOver30 ? 1 : 0);
        PlayerPrefs.SetInt("Ach_WinUnder20", Ach_WinUnder20 ? 1 : 0);
        PlayerPrefs.SetInt("Ach_WinUnder10", Ach_WinUnder10 ? 1 : 0);
        PlayerPrefs.SetInt("Ach_AvgTimeUnder20", Ach_AvgTimeUnder20 ? 1 : 0);
        PlayerPrefs.SetInt("Ach_AvgTimeUnder10", Ach_AvgTimeUnder10 ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadData()
    {
        Ach_10Wins = PlayerPrefs.GetInt("Ach_10Wins", 0) == 1;
        Ach_20Wins = PlayerPrefs.GetInt("Ach_20Wins", 0) == 1;
        Ach_50Wins = PlayerPrefs.GetInt("Ach_50Wins", 0) == 1;
        Ach_BlackWinOver30 = PlayerPrefs.GetInt("Ach_BlackWinOver30", 0) == 1;
        Ach_WhiteWinOver30 = PlayerPrefs.GetInt("Ach_WhiteWinOver30", 0) == 1;
        Ach_WinUnder20 = PlayerPrefs.GetInt("Ach_WinUnder20", 0) == 1;
        Ach_WinUnder10 = PlayerPrefs.GetInt("Ach_WinUnder10", 0) == 1;
        Ach_AvgTimeUnder20 = PlayerPrefs.GetInt("Ach_AvgTimeUnder20", 0) == 1;
        Ach_AvgTimeUnder10 = PlayerPrefs.GetInt("Ach_AvgTimeUnder10", 0) == 1;
    }
}