using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public int WinCount { get; private set; }   
    public int LoseCount { get; private set; }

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
        PlayerPrefs.Save();
    }
    private void LoadData()
    {
        WinCount = PlayerPrefs.GetInt("WinCount", 0);
        LoseCount = PlayerPrefs.GetInt("LoseCount", 0);
    }
}
