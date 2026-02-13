using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class TestMatch : MonoBehaviour
{
    [SerializeField] private StatUI statPopupUI;

    public void WinGame()
    {
        DataManager.Instance.AddWin();
        Debug.Log("승리하였습니다.");
        
    }

    public void LoseGame()
    {
        DataManager.Instance.AddLose();
        Debug.Log("패배하였습니다.");

        
    }
}