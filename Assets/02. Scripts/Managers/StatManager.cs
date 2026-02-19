using UnityEngine;

public class StatManager : MonoBehaviour
{
    public static StatManager Instance;

    // --- [1. 전적 데이터] ---
    public int WinCount { get; private set; }
    public int LoseCount { get; private set; }
    
    // 승률 계산을 위한 분모 (색깔별 게임 수)
    public int BlackGameCount { get; private set; }
    public int WhiteGameCount { get; private set; }
    public int BlackWinCount { get; private set; }
    public int WhiteWinCount { get; private set; }

    // --- [2. 평균 계산용 누적 데이터] ---
    public int TotalMyMoves { get; private set; }     // 내가 둔 수의 총합
    public float TotalMyTurnTime { get; private set; } // 내가 쓴 시간의 총합

    // --- [3. 기록 데이터] ---
    public int MaxMovesRecord { get; private set; } // 최장 대국
    public int MinMovesRecord { get; private set; } // 최단 대국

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

    // 게임 로직에서 호출할 함수
    public void ProcessGameResult(GameResult result)
    {
        // 1. 승패 기록
        if (result.isWin)
        {
            WinCount++;
            if (result.isBlack) BlackWinCount++;
            else WhiteWinCount++;
        }
        else
        {
            LoseCount++;
        }

        // 2. 색깔별 판 수 기록
        if (result.isBlack) BlackGameCount++;
        else WhiteGameCount++;

        // 3. 평균 계산을 위한 누적
        TotalMyMoves += result.myMoveCount;
        TotalMyTurnTime += result.myTurnTime;

        // 4. 최장/최단 기록 갱신
        if (result.totalMoveCount > MaxMovesRecord) 
            MaxMovesRecord = result.totalMoveCount;

        // (0이면 아직 기록 없는 거니까 바로 갱신, 아니면 더 작은 값으로)
        if (MinMovesRecord == 0 || result.totalMoveCount < MinMovesRecord) 
            MinMovesRecord = result.totalMoveCount;

        // 5. 저장
        SaveData();

        // 6. 업적 매니저 호출 (여기서 업적 체크)
        AchievementManager.Instance.CheckAchievements(result);
    }

    // --- [UI 표시용 Helper 함수들] ---
    
    // 흑돌 승률 (0~100)
    public float GetBlackWinRate()
    {
        if (BlackGameCount == 0) return 0f;
        return (float)BlackWinCount / BlackGameCount * 100f;
    }

    // 백돌 승률 (0~100)
    public float GetWhiteWinRate()
    {
        if (WhiteGameCount == 0) return 0f;
        return (float)WhiteWinCount / WhiteGameCount * 100f;
    }

    // 평균 착수 횟수
    public float GetAvgMoveCount()
    {
        int totalGames = WinCount + LoseCount;
        if (totalGames == 0) return 0f;
        return (float)TotalMyMoves / totalGames;
    }

    // 평균 턴 시간 (전체 누적 시간 / 전체 누적 착수)
    public float GetAvgTurnTime()
    {
        if (TotalMyMoves == 0) return 0f;
        return TotalMyTurnTime / TotalMyMoves;
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt("WinCount", WinCount);
        PlayerPrefs.SetInt("LoseCount", LoseCount);
        PlayerPrefs.SetInt("BlackGameCount", BlackGameCount);
        PlayerPrefs.SetInt("WhiteGameCount", WhiteGameCount);
        PlayerPrefs.SetInt("BlackWinCount", BlackWinCount);
        PlayerPrefs.SetInt("WhiteWinCount", WhiteWinCount);
        PlayerPrefs.SetInt("TotalMyMoves", TotalMyMoves);
        PlayerPrefs.SetFloat("TotalMyTurnTime", TotalMyTurnTime);
        PlayerPrefs.SetInt("MaxMovesRecord", MaxMovesRecord);
        PlayerPrefs.SetInt("MinMovesRecord", MinMovesRecord);
        PlayerPrefs.Save();
    }

    private void LoadData()
    {
        WinCount = PlayerPrefs.GetInt("WinCount", 0);
        LoseCount = PlayerPrefs.GetInt("LoseCount", 0);
        BlackGameCount = PlayerPrefs.GetInt("BlackGameCount", 0);
        WhiteGameCount = PlayerPrefs.GetInt("WhiteGameCount", 0);
        BlackWinCount = PlayerPrefs.GetInt("BlackWinCount", 0);
        WhiteWinCount = PlayerPrefs.GetInt("WhiteWinCount", 0);
        TotalMyMoves = PlayerPrefs.GetInt("TotalMyMoves", 0);
        TotalMyTurnTime = PlayerPrefs.GetFloat("TotalMyTurnTime", 0f);
        MaxMovesRecord = PlayerPrefs.GetInt("MaxMovesRecord", 0);
        MinMovesRecord = PlayerPrefs.GetInt("MinMovesRecord", 0);
    }
}