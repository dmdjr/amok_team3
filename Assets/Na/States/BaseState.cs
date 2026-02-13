using UnityEngine;

public abstract class BaseState
{
    // 타이머 기능
    protected float timeLimit = 30f;      // 제한 시간 (기본 30초)
    protected float currentTimer;         // 현재 남은 시간
    protected bool isTimerRunning;        // 타이머 가동 여부

    public virtual void OnEnter(GameLogic gameLogic)
    {
        // 상태 진입 시 타이머 초기화 및 시작
        currentTimer = timeLimit;
        isTimerRunning = true;
        Debug.Log($"{this.GetType().Name} 시작 - 제한 시간: {timeLimit}초");
    }

    // 매 프레임 시간을 깎는 로직 (GameLogic의 UpdateTick에서 호출 필요)
    public virtual void OnUpdate(GameLogic gameLogic)
    {
        if (!isTimerRunning) return;

        currentTimer -= Time.deltaTime;

        // UI 매니저를 통해 시간 표시 (UI 스크립트에 SetTimeUI가 있다고 가정)
        GameManager.Instance.SetTimeUI(currentTimer); // 임시 게임 매니저의 시간 표시 함수 호출

        if (currentTimer <= 0)
        {
            currentTimer = 0;
            isTimerRunning = false;
            OnTimeout(gameLogic); // 시간 초과 시 실행할 로직 호출
        }
    }

    public abstract void HandleMove(GameLogic gameLogic, int index);
    public abstract void OnExit(GameLogic gameLogic);
    public abstract void HandleNextTurn(GameLogic gameLogic);

    // 시간 초과 시 어떻게 할 것인지 자식 클래스(Player/AI)에서 정의
    protected abstract void OnTimeout(GameLogic gameLogic);

    public void ProcessMove(GameLogic gameLogic, int index, Constants.PlayerType playerType)
    {
        // 착수 시도 (가능하면 true 반환)
        // 기존 틱택토에서는 비어있는 곳이면 true 반환하지만, 오목에서는 렌주룰이 추가됨
        if (gameLogic.isPlaceable(index)) // *착수 가능 여부를 반환하는 함수
        {
            gameLogic.DrawMarker(index, playerType);
            gameLogic.PlaceMarker(index, playerType); // 마커 표시, 데이터 수정
            isTimerRunning = false; // 타이머 중지

            // var gameResult = gameLogic.CheckGameResult(); // 게임 결과 확인
            // if (gameResult == GameLogic.GameResult.None)
            // {
            //     HandleNextTurn(gameLogic);
            //     Debug.Log("턴 전환");
            // }
            // else
            // {
            //     gameLogic.EndGame(gameResult);
            //     Debug.Log("게임오버");
            // }
        }
        else // 착수가 불가능한 곳이면
        {
            // isTimerRunning = true;
        }
    }
}