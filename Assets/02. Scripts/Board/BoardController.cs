using UnityEngine;
using static Constants;

public class BoardController : MonoBehaviour
{
    [SerializeField] private Board[] boards;

    // Board가 눌렸을 시 작동할 함수 전달용
    public delegate void OnBlockClicked(int index);
    // 외부에서 이 delegate에 함수를 등록
    public OnBlockClicked onBlockClicked;

    private void Start()
    {
        InitBoard();
        Debug.Log("Start");
    }

    public void InitBoard()
    {
        for (int i = 0; i < boards.Length; i++)
        {
            // 외부에서 onBlockClicked에 등록한 함수를 Invoke하는 함수와 boardIndex를 board로 전달
            boards[i].InitMarker(i, boardIndex =>
            {
                onBlockClicked?.Invoke(boardIndex);
            });
        }
    }
    
    // 보드 전체 초기화
    public void ResetBoard()
    {
        foreach (var board in boards)
            board.SetMarker(Board.MarkerType.None);
    }

    // 특정 보드 위치에 특정 플레이어 타입에 해당하는 돌을 놓게 board에게 명령
    public void PlaceMarker(int boardIndex, PlayerType playerType)
    {
        switch (playerType)
        {
            case PlayerType.Player1:
                boards[boardIndex].SetMarker(Board.MarkerType.Black);
                break;
            case PlayerType.Player2:
                boards[boardIndex].SetMarker(Board.MarkerType.White);
                break;
        }
    }

    // 금수 위치인 마커에 x표시
    public void PlaceXMarker(int boardIndex, bool isX)
    {
        if (isX)
            boards[boardIndex].SetXMarker(Board.MarkerType.X);
        else
            boards[boardIndex].SetXMarker(Board.MarkerType.None);
    }

    // X마커 흰돌일땐 안보이게
    public void ToggleXMarker(PlayerType playerType )
    {
        bool isOn = playerType == PlayerType.Player1 ? true : false;
        
        foreach (var board in boards)
        {
            board.ToggleXMarker(isOn);
        }
    }

    // X마커 전부 초기화
    public void ResetXMarker()
    {
        foreach (var board in boards)
        {
            board.SetXMarker(Board.MarkerType.None);
        }
    }
    
    // 특정 위치 마커 지우기
    public void ClearMarker(int blockIndex)
    {
        boards[blockIndex].SetMarker(Board.MarkerType.None);
    }
    
    #region 보드 위치 잡기 용
    [ContextMenu("정렬 실행")]
    private void CreateBoard()
    {
        float interval = 1f / (BOARD_SIZE - 1);

        for (int i = 0; i < boards.Length; i++)
        {
            int j = i % BOARD_SIZE;
            int k = i / BOARD_SIZE;

            float posX = -0.5f + (j * interval);
            float posY = 0.5f - (k * interval);

            boards[i].transform.localPosition = new Vector3(posX, posY, 1);
            boards[i].transform.localScale = new Vector3(interval, interval, 1);

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(boards[i].transform);
#endif
        }

    }
    #endregion
}
