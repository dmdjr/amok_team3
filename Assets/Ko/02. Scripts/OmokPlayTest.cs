using System.Collections;
using UnityEngine;

public class OmokPlayTest : MonoBehaviour
{
    [Header("Refs")]
    public Board board2D;

    [Header("Prefabs")]
    public GameObject playerStonePrefab; // Player1 (X)
    public GameObject aiStonePrefab;     // Player2 (O)

    [Header("Options")]
    public bool playerGoesFirst = true;      // ✅ 선공/후공 선택(인스펙터)
    public float aiThinkDelay = 0.15f;       // ✅ AI 수 표시 지연(연출 + 프레임 분리)

    private const int N = 15;
    private Constants.PlayerType[,] board = new Constants.PlayerType[N, N];

    private Constants.PlayerType Human = Constants.PlayerType.Player1;
    private Constants.PlayerType AI = Constants.PlayerType.Player2;

    private bool isHumanTurn;
    private bool gameOver;
    private bool aiBusy;

    void Start()
    {
        if (board2D == null) board2D = FindObjectOfType<Board>();
        board2D.OnCellClicked += OnCellClicked;

        // ✅ 선공/후공 반영
        isHumanTurn = playerGoesFirst;
        gameOver = false;
        aiBusy = false;

        Debug.Log($"오목 AI 테스트 시작. 플레이어 {(playerGoesFirst ? "선공" : "후공")}");

        // ✅ 플레이어가 후공이면 AI가 먼저 둠(정중앙 고정)
        if (!playerGoesFirst)
        {
            StartCoroutine(AIStartAtCenter());
        }
    }

    private IEnumerator AIStartAtCenter()
    {
        aiBusy = true;

        // 한 프레임 양보 (플레이 시작 직후 렌더/초기화 안정화)
        yield return null;

        int mid = N / 2;
        if (board[mid, mid] == Constants.PlayerType.None)
        {
            Place(mid, mid, AI);
        }

        // (선택) 연출 딜레이
        if (aiThinkDelay > 0f)
            yield return new WaitForSeconds(aiThinkDelay);

        aiBusy = false;
        isHumanTurn = true;
    }

    private void OnCellClicked(int r, int c)
    {
        if (gameOver) return;
        if (aiBusy) return;         // ✅ AI 계산/착수 중에는 입력 무시
        if (!isHumanTurn) return;   // ✅ 사람 턴 아닐 때 무시
        if (board[r, c] != Constants.PlayerType.None) return;

        // ✅ 2) 사람 착수는 "즉시" 표시
        Place(r, c, Human);

        if (SimpleWinCheck(r, c, Human))
        {
            gameOver = true;
            Debug.Log("사람 승리");
            return;
        }

        // 사람 턴 종료 → AI 턴 시작
        isHumanTurn = false;
        StartCoroutine(ThinkAndMoveAI());
    }

    private IEnumerator ThinkAndMoveAI()
    {
        aiBusy = true;

        // ✅ 핵심: 사람 돌이 "바로 보이게" 하려면,
        // AI 계산을 같은 프레임에 하지 말고 한 프레임 넘긴다.
        yield return null;

        // (선택) AI 생각하는 느낌(원하면 0으로)
        if (aiThinkDelay > 0f)
            yield return new WaitForSeconds(aiThinkDelay);

        var mv = OmokAI.GetBestMove(board, AI);

        if (mv.HasValue)
        {
            int ar = mv.Value.row;
            int ac = mv.Value.col;

            // 안전장치
            if (ar >= 0 && ac >= 0 && ar < N && ac < N && board[ar, ac] == Constants.PlayerType.None)
            {
                Place(ar, ac, AI);

                if (SimpleWinCheck(ar, ac, AI))
                {
                    gameOver = true;
                    Debug.Log("AI 승리");
                    aiBusy = false;
                    yield break;
                }
            }
        }

        aiBusy = false;
        isHumanTurn = true;
    }

    private void Place(int r, int c, Constants.PlayerType p)
    {
        board[r, c] = p;

        var prefab = (p == Human) ? playerStonePrefab : aiStonePrefab;
        Vector3 pos = board2D.CellToWorld(r, c);
        Instantiate(prefab, pos, Quaternion.identity);
    }

    // 임시 승리 체크(팀 룰 엔진 붙으면 교체)
    private bool SimpleWinCheck(int r, int c, Constants.PlayerType who)
    {
        (int dr, int dc)[] dirs = { (1,0), (0,1), (1,1), (1,-1) };
        foreach (var (dr, dc) in dirs)
        {
            int cnt = 1;
            cnt += CountDir(r, c, dr, dc, who);
            cnt += CountDir(r, c, -dr, -dc, who);
            if (cnt >= 5) return true;
        }
        return false;
    }

    private int CountDir(int r, int c, int dr, int dc, Constants.PlayerType who)
    {
        int cnt = 0;
        int nr = r + dr, nc = c + dc;
        while (nr >= 0 && nc >= 0 && nr < N && nc < N && board[nr, nc] == who)
        {
            cnt++;
            nr += dr;
            nc += dc;
        }
        return cnt;
    }
}
