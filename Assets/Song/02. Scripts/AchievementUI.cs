using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AchievementUI : MonoBehaviour
{
    [SerializeField] private TMP_Text txt_5Wins;
    [SerializeField] private TMP_Text txt_10Wins;
    [SerializeField] private TMP_Text txt_20Wins;

    [SerializeField] private Color unlockColor = Color.red;
    [SerializeField] private Color lockColor = Color.black;

    private void OnEnable()
    {
        UpdateUI();
    }
    public void UpdateUI()
    {
        // 5승 업적 확인
        if (DataManager.Instance.Ach_5Wins)
            txt_5Wins.color = unlockColor;
        else
            txt_5Wins.color = lockColor;

        // 10승 업적 확인
        if (DataManager.Instance.Ach_10Wins)
            txt_10Wins.color = unlockColor;
        else
            txt_10Wins.color = lockColor;

        // 20승 업적 확인
        if (DataManager.Instance.Ach_20Wins)
            txt_20Wins.color = unlockColor;
        else
            txt_20Wins.color = lockColor;
    }
}