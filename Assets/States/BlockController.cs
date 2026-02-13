using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.Timeline;

namespace Yejin
{
    public class BlockController : MonoBehaviour
{
    private Block[] blocks;
    [SerializeField] private GameObject blockPrefab;

    public delegate void OnBlockClicked(int index);
    public OnBlockClicked onBlockClicked;

    void Awake()
    {
        CreateBlocks();
    }

    // 블록 생성
    public void CreateBlocks()
    {
        blocks = new Block[Constants.BOARD_SIZE * Constants.BOARD_SIZE];
        for (int i = 0; i < Constants.BOARD_SIZE; i++)
        {
            for (int j = 0; j < Constants.BOARD_SIZE; j++)
            {
                int index = i * Constants.BOARD_SIZE + j;
                blocks[index] = Instantiate(blockPrefab, new Vector3(j, -i, 0), Quaternion.identity).GetComponent<Block>();
            }
        }
    }

    // 블록 초기화
    public void InitBlocks()
    {
        for (int i = 0; i < blocks.Length; i++)
        {
            blocks[i].InitMarker(i, blockIndex =>
            {
                onBlockClicked?.Invoke(blockIndex);
            });
        }
    }

    // 특정 블록에 마커 설정
    public void PlaceMarker(int blockIndex, Constants.PlayerType playerType)
    {
        switch (playerType)
        {
            case Constants.PlayerType.Player1:
                blocks[blockIndex].SetMarker(Block.MarkerType.O);
                break;
            case Constants.PlayerType.Player2:
                blocks[blockIndex].SetMarker(Block.MarkerType.X);
                break;
        }
    }

    // **특정 블록의 마커 제거
    public void ClearMarker(int blockIndex)
    {
        blocks[blockIndex].SetMarker(Block.MarkerType.None);
    }
}
}