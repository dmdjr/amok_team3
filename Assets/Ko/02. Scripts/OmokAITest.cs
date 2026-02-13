using UnityEngine;

public class OmokAITestRunner : MonoBehaviour
{
    private const int N = 15;

    // 여기서 "AI가 누구인지" 정합니다.
    // 예: Player2가 AI라고 가정
    public Constants.PlayerType aiType = Constants.PlayerType.Player2;
    public Constants.PlayerType humanType = Constants.PlayerType.Player1;

    void Start()
    {
        // 1) 보드 생성
        var board = new Constants.PlayerType[N, N];

        // 2) 테스트 케이스 세팅
        // 원하는 상황을 직접 만들어두고 AI가 어떤 수를 두는지 확인합니다.

        // [케이스 1] AI가 즉시 이기는 수가 있는가?
        // AI 돌 4개가 연속되어 있고 한 칸만 비어있게 만들기
        Place(board, 7, 7, aiType);
        Place(board, 7, 8, aiType);
        Place(board, 7, 9, aiType);
        Place(board, 7, 10, aiType);
        // (7,11) 또는 (7,6) 두면 5목 완성 가능하게

        // [케이스 2] 상대가 즉시 이기는 걸 막는가?
        // 상대 돌 4개가 연속된 상황
        Place(board, 10, 3, humanType);
        Place(board, 10, 4, humanType);
        Place(board, 10, 5, humanType);
        Place(board, 10, 6, humanType);
        // (10,2) 또는 (10,7) 막아야 함

        Debug.Log("=== Before ===");
        PrintBoard(board);

        // 3) AI 수 계산
        var move = OmokAI.GetBestMove(board, aiType);

        if (!move.HasValue)
        {
            Debug.LogError("AI returned null move");
            return;
        }

        Debug.Log($"AI Move => ({move.Value.row}, {move.Value.col})");

        // 4) 실제로 둬보고 출력
        Place(board, move.Value.row, move.Value.col, aiType);

        Debug.Log("=== After ===");
        PrintBoard(board);
    }

    private void Place(Constants.PlayerType[,] board, int r, int c, Constants.PlayerType p)
    {
        board[r, c] = p;
    }

    private void PrintBoard(Constants.PlayerType[,] board)
    {
        // 콘솔이 너무 길어지는 게 싫으면 15x15 전체 출력 대신
        // 중심 근처만 출력하도록 바꿔도 됩니다.
        for (int r = 0; r < N; r++)
        {
            string line = "";
            for (int c = 0; c < N; c++)
            {
                line += board[r, c] switch
                {
                    Constants.PlayerType.None => ". ",
                    Constants.PlayerType.Player1 => "X ",
                    Constants.PlayerType.Player2 => "O ",
                    _ => "? "
                };
            }
            Debug.Log(line);
        }
    }
}
