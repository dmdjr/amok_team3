using UnityEngine;

public abstract class BaseState
{
    // 타이머 기능
    protected float timeLimit = 30f;      // 제한 시간
    private float _currentTimer;         // 현재 남은 시간
    protected bool isTimerRunning;        // 타이머 가동 여부

    public float CurrentTimer => _currentTimer;

    public virtual void OnEnter(GameLogic gameLogic)
    {
        // 상태 진입 시 타이머 초기화 및 시작
        _currentTimer = timeLimit;
        isTimerRunning = true;
    }

    // 매 프레임 시간을 깎는 로직 (GameLogic의 UpdateTick에서 호출 필요)
    public virtual void OnUpdate(GameLogic gameLogic)
    {
        if (!isTimerRunning) return;

        _currentTimer -= Time.deltaTime;

        GameManager.Instance.SetTimeUI(_currentTimer); // 임시 게임 매니저의 시간 표시 함수 호출

        if (_currentTimer <= 0)
        {
            _currentTimer = 0;
            isTimerRunning = false;
            OnTimeout(gameLogic); // 시간 초과 시 실행할 로직 호출
        }
    }

    public abstract void HandleMove(GameLogic gameLogic, int index);
    public abstract void OnExit(GameLogic gameLogic);
    public abstract void HandleNextTurn(GameLogic gameLogic);

    protected abstract void OnTimeout(GameLogic gameLogic); // 시간 초과 시 어떻게 할 것인지 자식 클래스(Player/AI)에서 정의

    public void ProcessMove(GameLogic gameLogic, int index, Constants.PlayerType playerType)
    {
        if (gameLogic.IsPlaceable(index, playerType)) // 착수 가능 여부를 반환하는 함수
        {
            gameLogic.DrawMarker(index, playerType);
            gameLogic.PlaceMarker(index, playerType); // 마커 표시, 데이터 수정
            isTimerRunning = false; // 타이머 중지

            var gameResult = gameLogic.CheckGameResult(); // 게임 결과 확인
            if (gameResult == GameLogic.GameResult.None)
            {
                HandleNextTurn(gameLogic);
                Debug.Log("턴 전환");
            }
            else
            {
                gameLogic.EndGame(gameResult);
                Debug.Log("게임오버");
            }
        }
        else // 착수가 불가능한 곳이면
        {
            // isTimerRunning = true;
        }
    }
}