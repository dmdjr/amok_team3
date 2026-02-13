using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StatUI : MonoBehaviour
{
    [SerializeField] private TMP_Text recordText;
    [SerializeField] private TMP_Text rateText;

    private void OnEnable()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        // 데이터 가져오기
        int wins = DataManager.Instance.WinCount;
        int loses = DataManager.Instance.LoseCount;
        int total = wins + loses;

        // 승률 계산 
        float winRate = 0f;
        if (total > 0)
        {
            winRate = (float)wins / total * 100f;
        }

        // 텍스트 갱신
        recordText.text = $"{total}전 {wins}승 {loses}패";
        rateText.text = $"전체 승률 : {winRate:F2}%"; 
    }
}