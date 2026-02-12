using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public int WinCount { get; private set; }
    public int LoseCount { get; private set; }


    // 업적 달성 여부(임시)
    public bool Ach_5Wins { get; private set; }
    public bool Ach_10Wins { get; private set; }
    public bool Ach_20Wins { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadData();
        }
        else
        {
            Destroy(gameObject);
        }

    }

    public void AddWin()
    {
        WinCount++;
        CheckAchievements();
        SaveData();
    }
    public void AddLose()
    {
        LoseCount++;
        SaveData();
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt("WinCount", WinCount);
        PlayerPrefs.SetInt("LoseCount", LoseCount);

        PlayerPrefs.SetInt("Ach_5Wins", Ach_5Wins ? 1 : 0);
        PlayerPrefs.SetInt("Ach_10Wins", Ach_10Wins ? 1 : 0);
        PlayerPrefs.SetInt("Ach_20Wins", Ach_20Wins ? 1 : 0);

        PlayerPrefs.Save();
    }
    private void LoadData()
    {
        WinCount = PlayerPrefs.GetInt("WinCount", 0);
        LoseCount = PlayerPrefs.GetInt("LoseCount", 0);

        Ach_5Wins = PlayerPrefs.GetInt("Ach_5Wins", 0) == 1;
        Ach_10Wins = PlayerPrefs.GetInt("Ach_10Wins", 0) == 1;
        Ach_20Wins = PlayerPrefs.GetInt("Ach_20Wins", 0) == 1;
    }
    private void CheckAchievements()
    {
        if (WinCount >= 5) Ach_5Wins = true;
        if (WinCount >= 10) Ach_10Wins = true;
        if (WinCount >= 20) Ach_20Wins = true;
    }
}
