

public class GameStat
{
    private Constants.PlayerType _me;
    public int CurrentTotalMoves { get; private set; }  // 총 착수 수
    public int MyMoveCount { get; private set; }        // 내 착수 수
    public float TotalMyThinkingTime { get; private set; }   // 이번 게임에서 내가 쓴 총 시간

    public GameStat(Constants.PlayerType me)
    {
        _me = me;
    }

    public void AddGameStat(Constants.PlayerType playerType, float currentTimer)
    {
        // 착수 확정 시에 총 착수 수 증가
        CurrentTotalMoves++;

        // '나'의 턴일 시, 나의 착수 수(myMoveCount) 증가 및 걸린 시간을 '내'가 쓴 총 시간(myTurnTime)에 추가
        if (playerType == _me)
        {
            MyMoveCount++;
            TotalMyThinkingTime += currentTimer;
        }
    }
    
    public void StatReset()
    {
        CurrentTotalMoves = 0;
        MyMoveCount = 0;
        TotalMyThinkingTime = 0;
    }
}
