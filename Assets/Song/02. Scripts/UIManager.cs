using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject statPopup;
    [SerializeField] private GameObject achievementPopup;

    void Start()
    {
        CloseAllPopups();
    }
    
    public void OpenStatPopup()
    {
        statPopup.SetActive(true);
    }

    public void OpenAchievementPopup()
    {
        achievementPopup.SetActive(true);
    }

    private void CloseAllPopups()
    {
        statPopup.SetActive(false);
        achievementPopup.SetActive(false);
    }
}
