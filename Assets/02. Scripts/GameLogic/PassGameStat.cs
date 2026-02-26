using UnityEngine;

public class PassGameStat : MonoBehaviour
{
    public int CurrentTotalMoves { get; private set; }  // 총 착수 수
    public int MyMoveCount { get; private set; }        // 내 착수 수
    public float TotalMyThinkingTime { get; private set; }   // 이번 게임에서 내가 쓴 총 시간

    
    
    public void StatReset()
    {
        CurrentTotalMoves = 0;
        MyMoveCount = 0;
        TotalMyThinkingTime = 0;
    }
}
