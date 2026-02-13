using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Board : MonoBehaviour
{
    public int size = 15;
    public float cellSize = 0.6f;
    public Vector2 origin = new Vector2(-4.2f, -4.2f);

    public float lineWidth = 0.03f;

    public event Action<int, int> OnCellClicked;

    private Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Start()
    {
        GenerateGridLines();
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 world = cam.ScreenToWorldPoint(
                new Vector3(screenPos.x, screenPos.y, Mathf.Abs(cam.transform.position.z))
            );

            var cell = WorldToCell(world);
            if (cell.HasValue)
                OnCellClicked?.Invoke(cell.Value.r, cell.Value.c);
        }
    }

    public Vector3 CellToWorld(int r, int c)
    {
        return new Vector3(origin.x + c * cellSize, origin.y + r * cellSize, 0f);
    }

    public (int r, int c)? WorldToCell(Vector3 world)
    {
        float fx = (world.x - origin.x) / cellSize;
        float fy = (world.y - origin.y) / cellSize;

        int c = Mathf.RoundToInt(fx);
        int r = Mathf.RoundToInt(fy);

        if (r < 0 || c < 0 || r >= size || c >= size) return null;
        return (r, c);
    }

    private void GenerateGridLines()
    {
        Shader shader = Shader.Find("Sprites/Default");
        Material lineMaterial = new Material(shader);

        // 세로선
        for (int c = 0; c < size; c++)
        {
            Vector3 p0 = new Vector3(origin.x + c * cellSize, origin.y, 0f);
            Vector3 p1 = new Vector3(origin.x + c * cellSize, origin.y + (size - 1) * cellSize, 0f);
            CreateLine(lineMaterial, p0, p1);
        }

        // 가로선
        for (int r = 0; r < size; r++)
        {
            Vector3 p0 = new Vector3(origin.x, origin.y + r * cellSize, 0f);
            Vector3 p1 = new Vector3(origin.x + (size - 1) * cellSize, origin.y + r * cellSize, 0f);
            CreateLine(lineMaterial, p0, p1);
        }
    }

    private void CreateLine(Material mat, Vector3 a, Vector3 b)
    {
        GameObject go = new GameObject("GridLine");
        go.transform.SetParent(transform);

        var lr = go.AddComponent<LineRenderer>();
        lr.material = mat;
        lr.positionCount = 2;
        lr.SetPosition(0, a);
        lr.SetPosition(1, b);
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.useWorldSpace = true;
        lr.sortingOrder = 0;
    }
}
