
[System.Serializable]
public class GameResult
{
    public bool isWin; // 승리 여부(false면 패배)
    public bool isBlack; // 흑돌 여부(false면 백돌)
    
    public int totalMoveCount; // 총 착수 수 (예: 흑30 + 백 29 = 59수) -> 최단, 최장 대국 기록용
    public int myMoveCount; // 내 착수 수 (평균 착수 횟수 기록용)

    public float myTurnTime; // 이번 게임에서 내가 쓴 총 시간 (평균 턴 시간 기록용)
    
    public GameResult(bool isWin, bool isBlack, int totalMoveCount, int myMoveCount, float myTurnTime)
    {
        this.isWin = isWin;
        this.isBlack = isBlack;
        this.totalMoveCount = totalMoveCount;
        this.myMoveCount = myMoveCount;
        this.myTurnTime = myTurnTime;
    }
}