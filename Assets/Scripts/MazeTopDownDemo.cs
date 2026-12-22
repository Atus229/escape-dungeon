using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class MazeTopDownDemo : MonoBehaviour
{
    [Header("Prefabs (Kéo từ Assets/Prefabs vào)")]
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject floorPrefab;

    [Header("Maze Config (Khớp GameplayScene = 10)")]
    [SerializeField] private int width = 9;
    [SerializeField] private int height = 9;
    [SerializeField] private float cellSize = 10f;

    [Header("Timing (Đã giảm tốc độ để nhìn rõ từng bước)")]
    [Range(0.25f, 3f)]
    [SerializeField] private float speedMultiplier = 1f;       // Kéo nhỏ (<1) nếu muốn chậm nữa, kéo lớn (>1) nếu muốn nhanh hơn
    [SerializeField] private float carveStepDelay = 0.085f;    // Thời gian dừng mỗi bước tiến
    [SerializeField] private float wallFlashDelay = 0.065f;    // Thời gian tường nháy đỏ trước khi vỡ
    [SerializeField] private float backtrackStepDelay = 0.045f;// Thời gian lùi backtrack
    [SerializeField] private float pathDrawStepDelay = 0.065f; // Thời gian vẽ in đậm từng ô đường ra

    [Header("Colors - Quá trình sinh mê cung")]
    [SerializeField] private Color currentHeadColor = new Color(1f, 0.75f, 0.05f, 0.92f);   // Vàng: ô đang xét
    [SerializeField] private Color inStackColor = new Color(0.95f, 0.45f, 0.10f, 0.65f);    // Cam: đường trong Stack
    [SerializeField] private Color completedColor = new Color(0.18f, 0.78f, 0.70f, 0.42f);  // Xanh ngọc: đã backtrack
    [SerializeField] private Color wallDestroyColor = new Color(1f, 0.15f, 0.25f, 1f);      // Đỏ: tường bị phá

    [Header("Colors - In đậm đường ra cuối cùng")]
    [SerializeField] private Color dimmedMazeColor = new Color(0.15f, 0.22f, 0.28f, 0.22f); // Làm dịu các ô không thuộc đường ra
    [SerializeField] private Color startCellColor = new Color(0.15f, 0.95f, 0.40f, 0.95f);  // Xanh lá đậm: Ô Bắt đầu (0,0)
    [SerializeField] private Color exitCellColor = new Color(1f, 0.18f, 0.22f, 0.95f);      // Đỏ đậm: Ô Thoát (W-1, H-1)
    [SerializeField] private Color finalPathCellColor = new Color(1f, 0.85f, 0.10f, 0.88f); // Vàng kim đậm: Ô thuộc đường ra
    [SerializeField] private Color finalPathLineColor = new Color(1f, 0.96f, 0.55f, 1f);    // Trắng vàng sáng: Dải LineRenderer in đậm
    [SerializeField] private float pathLineWidth = 2.6f;                                    // Độ dày đường kẻ in đậm

    // 0: Phải (+X), 1: Trái (-X), 2: Trên (+Y), 3: Dưới (-Y)
    private bool[,,] _openPassages;
    private GameObject[,] _vWalls;
    private GameObject[,] _hWalls;
    private Renderer[,] _cellOverlays;
    private bool[,] _visited;

    private Material _overlayBaseMat;
    private Material _wallRedMat;
    private LineRenderer _solutionLine;
    private Coroutine _activeRoutine;
    private bool _isRunning;

    private void Start()
    {
        SetupBrightTopDownEnvironment();
        SetupMaterials();
        SetupSolutionLineRenderer();
        BuildInitialFullGrid();
    }

    private void Update()
    {
        // SPACE: Bắt đầu chạy
        if (Input.GetKeyDown(KeyCode.Space) && !_isRunning)
        {
            _activeRoutine = StartCoroutine(RunCarveAndHighlightExit());
        }

        // R: Reset tạo lại mê cung mới ngay trong Play Mode
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetDemo();
        }
    }

    private void ResetDemo()
    {
        if (_activeRoutine != null) StopCoroutine(_activeRoutine);
        _isRunning = false;

        if (_solutionLine != null) _solutionLine.positionCount = 0;

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (_solutionLine != null && child == _solutionLine.transform) continue;
            Destroy(child.gameObject);
        }

        BuildInitialFullGrid();
    }

    private void SetupBrightTopDownEnvironment()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.78f, 0.80f, 0.86f);
        RenderSettings.fog = false;

        Light dirLight = FindFirstObjectByType<Light>();
        if (dirLight == null)
        {
            var lightObj = new GameObject("TopDownLight");
            dirLight = lightObj.AddComponent<Light>();
            dirLight.type = LightType.Directional;
        }
        dirLight.intensity = 1.5f;
        dirLight.color = Color.white;
        dirLight.transform.rotation = Quaternion.Euler(65f, -30f, 0f);

        Camera cam = Camera.main;
        if (cam == null)
        {
            var camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
        }

        float centerX = (width - 1) * cellSize * 0.5f;
        float centerZ = (height - 1) * cellSize * 0.5f;

        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(width, height) * cellSize * 0.57f;
        cam.transform.position = new Vector3(centerX, 60f, centerZ);
        cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.09f, 0.12f);
    }

    private void SetupMaterials()
    {
        Shader unlitShader = Shader.Find("Sprites/Default");
        if (unlitShader == null) unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
        _overlayBaseMat = new Material(unlitShader);

        Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
        if (litShader == null) litShader = unlitShader;
        _wallRedMat = new Material(litShader);
        _wallRedMat.color = wallDestroyColor;
        if (_wallRedMat.HasProperty("_BaseColor"))
            _wallRedMat.SetColor("_BaseColor", wallDestroyColor);
    }

    private void SetupSolutionLineRenderer()
    {
        var lineObj = new GameObject("BoldExitPathLine");
        lineObj.transform.SetParent(transform);
        _solutionLine = lineObj.AddComponent<LineRenderer>();
        _solutionLine.material = new Material(_overlayBaseMat);
        _solutionLine.startColor = finalPathLineColor;
        _solutionLine.endColor = finalPathLineColor;
        _solutionLine.startWidth = pathLineWidth;
        _solutionLine.endWidth = pathLineWidth;
        _solutionLine.numCornerVertices = 6;
        _solutionLine.numCapVertices = 6;
        _solutionLine.useWorldSpace = true;
        _solutionLine.positionCount = 0;
    }

    private void BuildInitialFullGrid()
    {
        _visited = new bool[width, height];
        _openPassages = new bool[width, height, 4];
        _cellOverlays = new Renderer[width, height];
        _vWalls = new GameObject[width + 1, height];
        _hWalls = new GameObject[width, height + 1];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 center = new Vector3(x * cellSize, 0.5f, y * cellSize);
                Instantiate(floorPrefab, center, Quaternion.identity, transform);

                GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(quad.GetComponent<Collider>());
                quad.transform.SetParent(transform);
                quad.transform.position = new Vector3(x * cellSize, 0.75f, y * cellSize);
                quad.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                quad.transform.localScale = new Vector3(cellSize * 0.84f, cellSize * 0.84f, 1f);

                Renderer r = quad.GetComponent<Renderer>();
                r.material = new Material(_overlayBaseMat);
                r.material.color = Color.clear;
                _cellOverlays[x, y] = r;
            }
        }

        // Đánh dấu sẵn ô Start (Xanh lá) và Exit (Đỏ) ngay từ đầu
        SetCellColor(new Vector2Int(0, 0), startCellColor);
        SetCellColor(new Vector2Int(width - 1, height - 1), exitCellColor);

        for (int x = 0; x <= width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = new Vector3(x * cellSize - cellSize * 0.5f, 0f, y * cellSize);
                _vWalls[x, y] = Instantiate(wallPrefab, pos, Quaternion.Euler(0f, 90f, 0f), transform);
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y <= height; y++)
            {
                Vector3 pos = new Vector3(x * cellSize, 0f, y * cellSize - cellSize * 0.5f);
                _hWalls[x, y] = Instantiate(wallPrefab, pos, Quaternion.identity, transform);
            }
        }
    }

    private IEnumerator RunCarveAndHighlightExit()
    {
        _isRunning = true;
        var rng = new System.Random();
        var stack = new Stack<Vector2Int>();

        Vector2Int start = new Vector2Int(0, 0);
        Vector2Int exit = new Vector2Int(width - 1, height - 1);

        _visited[start.x, start.y] = true;
        stack.Push(start);
        SetCellColor(start, currentHeadColor);

        yield return new WaitForSeconds(0.4f);

        // GIAI ĐOẠN 1: Đục tường sinh mê cung (Recursive Backtracker)
        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();
            SetCellColor(current, currentHeadColor);

            List<Vector2Int> neighbors = GetUnvisitedNeighbors(current);
            if (neighbors.Count > 0)
            {
                Vector2Int next = neighbors[rng.Next(neighbors.Count)];

                RecordOpenPassage(current, next);
                GameObject wall = GetWallBetween(current, next);
                if (wall != null)
                {
                    foreach (var mr in wall.GetComponentsInChildren<Renderer>())
                    {
                        mr.material = _wallRedMat;
                    }
                    yield return new WaitForSeconds(ScaledDelay(wallFlashDelay));
                    Destroy(wall);
                }

                SetCellColor(current, inStackColor);
                _visited[next.x, next.y] = true;
                stack.Push(next);
                SetCellColor(next, currentHeadColor);

                yield return new WaitForSeconds(ScaledDelay(carveStepDelay));
            }
            else
            {
                Vector2Int popped = stack.Pop();
                SetCellColor(popped, completedColor);
                yield return new WaitForSeconds(ScaledDelay(backtrackStepDelay));
            }
        }

        // Nghỉ nửa nhịp khi mê cung vừa đục xong
        SetCellColor(start, startCellColor);
        SetCellColor(exit, exitCellColor);
        yield return new WaitForSeconds(0.5f);

        // GIAI ĐOẠN 2: Làm dịu nền & In đậm đường ra cuối cùng bằng DFS
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int c = new Vector2Int(x, y);
                if (c != start && c != exit)
                    SetCellColor(c, dimmedMazeColor);
            }
        }

        List<Vector2Int> exitPath = FindExitPathDFS(start, exit);
        _solutionLine.positionCount = 0;

        for (int i = 0; i < exitPath.Count; i++)
        {
            Vector2Int step = exitPath[i];
            if (step != start && step != exit)
            {
                SetCellColor(step, finalPathCellColor);
            }

            _solutionLine.positionCount = i + 1;
            Vector3 linePos = new Vector3(step.x * cellSize, 1.35f, step.y * cellSize);
            _solutionLine.SetPosition(i, linePos);

            yield return new WaitForSeconds(ScaledDelay(pathDrawStepDelay));
        }
    }

    private float ScaledDelay(float baseDelay)
    {
        float mult = Mathf.Max(0.1f, speedMultiplier);
        return baseDelay / mult;
    }

    private void RecordOpenPassage(Vector2Int a, Vector2Int b)
    {
        if (b.x == a.x + 1) { _openPassages[a.x, a.y, 0] = true; _openPassages[b.x, b.y, 1] = true; }
        else if (b.x == a.x - 1) { _openPassages[a.x, a.y, 1] = true; _openPassages[b.x, b.y, 0] = true; }
        else if (b.y == a.y + 1) { _openPassages[a.x, a.y, 2] = true; _openPassages[b.x, b.y, 3] = true; }
        else if (b.y == a.y - 1) { _openPassages[a.x, a.y, 3] = true; _openPassages[b.x, b.y, 2] = true; }
    }

    private List<Vector2Int> FindExitPathDFS(Vector2Int start, Vector2Int exit)
    {
        var visited = new bool[width, height];
        var parent = new Vector2Int[width, height];
        var stack = new Stack<Vector2Int>();

        visited[start.x, start.y] = true;
        stack.Push(start);

        Vector2Int[] deltas = {
            new Vector2Int(1, 0),  // 0: Phải
            new Vector2Int(-1, 0), // 1: Trái
            new Vector2Int(0, 1),  // 2: Trên
            new Vector2Int(0, -1)  // 3: Dưới
        };

        while (stack.Count > 0)
        {
            Vector2Int cur = stack.Pop();
            if (cur == exit) break;

            for (int dir = 0; dir < 4; dir++)
            {
                if (!_openPassages[cur.x, cur.y, dir]) continue;
                Vector2Int nxt = cur + deltas[dir];
                if (nxt.x >= 0 && nxt.x < width && nxt.y >= 0 && nxt.y < height && !visited[nxt.x, nxt.y])
                {
                    visited[nxt.x, nxt.y] = true;
                    parent[nxt.x, nxt.y] = cur;
                    stack.Push(nxt);
                }
            }
        }

        var path = new List<Vector2Int>();
        Vector2Int trace = exit;
        while (true)
        {
            path.Add(trace);
            if (trace == start) break;
            trace = parent[trace.x, trace.y];
        }
        path.Reverse();
        return path;
    }

    private void SetCellColor(Vector2Int cell, Color c)
    {
        _cellOverlays[cell.x, cell.y].material.color = c;
    }

    private List<Vector2Int> GetUnvisitedNeighbors(Vector2Int c)
    {
        var list = new List<Vector2Int>(4);
        Vector2Int[] dirs = {
            new Vector2Int(c.x + 1, c.y),
            new Vector2Int(c.x - 1, c.y),
            new Vector2Int(c.x, c.y + 1),
            new Vector2Int(c.x, c.y - 1)
        };
        foreach (var d in dirs)
        {
            if (d.x >= 0 && d.x < width && d.y >= 0 && d.y < height && !_visited[d.x, d.y])
                list.Add(d);
        }
        return list;
    }

    private GameObject GetWallBetween(Vector2Int a, Vector2Int b)
    {
        if (b.x == a.x + 1) return _vWalls[a.x + 1, a.y];
        if (b.x == a.x - 1) return _vWalls[a.x, a.y];
        if (b.y == a.y + 1) return _hWalls[a.x, a.y + 1];
        if (b.y == a.y - 1) return _hWalls[a.x, a.y];
        return null;
    }
}