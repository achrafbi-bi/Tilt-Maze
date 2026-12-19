using System.Collections.Generic;
using UnityEngine;

namespace TiltMaze
{
    // Builds a seeded maze (same idea as the HTML demo) under the BoardRig when the level starts.
    // Nothing is saved in the scene or in the prefab: the maze exists only while the game runs.
    [DefaultExecutionOrder(-200)]
    public class MazeBuilder : MonoBehaviour
    {
        [Header("Maze")]
        [SerializeField] private int seed = 13;
        [SerializeField] private int columns = 8;
        [SerializeField] private int rows = 6;
        [SerializeField] private int holeCount = 2;
        [SerializeField] private int checkpointCount = 1;

        [Header("Sizes (units)")]
        [SerializeField] private float cellSize = 2f;
        [SerializeField] private float wallThickness = 0.3f;
        [SerializeField] private float wallHeight = 1.2f;
        [SerializeField] private float holeSize = 0.9f;

        [Header("Colors (change them per level)")]
        [SerializeField] private Color floorColor = new Color(0.82f, 0.68f, 0.47f);
        [SerializeField] private Color wallColor = new Color(0.36f, 0.22f, 0.13f);
        [SerializeField] private Color trailColor = new Color(1f, 1f, 1f, 0.8f);

        [Header("Ice patches (slippery floor)")]
        [SerializeField] private int iceCount = 0;
        [SerializeField] private int iceLength = 2;

        [Header("Ball feel (heavy, no bounce)")]
        [SerializeField] private float ballMass = 3f;
        [SerializeField] private float ballLinearDamping = 0.3f;
        [SerializeField] private float ballAngularDamping = 0.5f;
        [SerializeField] private float ballFriction = 0.3f;
        [SerializeField] private float ballMaxDepenetration = 2.5f;
        [SerializeField] private int ballSolverIterations = 20;
        [SerializeField] private int ballSolverVelocityIterations = 10;

        private const float FloorTop = 0.25f;
        private const float FloorThickness = 1f;

        private static readonly Vector2Int[] Dirs =
        {
            Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down
        };
        private static readonly float[] HoleFractions = { 0.19f, 0.68f, 0.29f, 0.83f };
        private static readonly float[] IceFractions = { 0.52f, 0.80f, 0.35f };
        private static readonly int[] Offsets = { 0, 1, -1, 2, -2, 3, -3 };

        private static readonly Color IceColor = new Color(0.70f, 0.90f, 1.00f);
        private static readonly Color GoalColor = new Color(0.20f, 0.80f, 0.35f);
        private static readonly Color CheckpointColor = new Color(0.20f, 0.50f, 0.90f);

        private struct HoleInfo
        {
            public bool alongZ;
            public bool lowSide;
        }

        private Transform board;
        private Transform root;
        private Transform spawnPoint;
        private Vector2 origin;

        private bool[,] vWall; // [columns + 1, rows]: wall on the left edge of cell (c, r)
        private bool[,] hWall; // [columns, rows + 1]: wall on the bottom edge of cell (c, r)
        private List<Vector2Int> path;
        private readonly List<int> checkpointIdx = new List<int>();
        private readonly Dictionary<Vector2Int, HoleInfo> holes = new Dictionary<Vector2Int, HoleInfo>();
        private readonly HashSet<Vector2Int> iceCells = new HashSet<Vector2Int>();
        private PhysicsMaterial iceMaterial;

        // Read-only: SessionLogger writes the seed in the CSV.
        public int Seed => seed;

        private void Awake()
        {
            if (columns < 3 || rows < 3)
            {
                Debug.LogError($"{name}: MazeBuilder 'columns' and 'rows' must both be at least 3.", this);
                enabled = false;
                return;
            }

            BoardTilt boardTilt = FindFirstObjectByType<BoardTilt>();
            if (boardTilt == null)
            {
                Debug.LogError($"{name}: MazeBuilder found no BoardTilt (BoardRig) in the scene.", this);
                enabled = false;
                return;
            }

            BallRespawn respawn = FindFirstObjectByType<BallRespawn>();
            if (respawn == null)
            {
                Debug.LogError($"{name}: MazeBuilder found no BallRespawn (Ball) in the scene.", this);
                enabled = false;
                return;
            }

            board = boardTilt.transform;
            origin = new Vector2(-columns * cellSize * 0.5f, -rows * cellSize * 0.5f);

            DisableOldContent();

            GenerateMaze();
            path = FindPath(new Vector2Int(0, 0), new Vector2Int(columns - 1, rows - 1));
            ChooseCheckpoints();
            ChooseHoles();
            ChooseIce();

            root = new GameObject("GeneratedMaze").transform;
            root.SetParent(board, false);

            BuildFloor();
            BuildWalls();
            List<Transform> checkpoints = BuildZones();
            BuildFallZone();

            respawn.Configure(spawnPoint, checkpoints.ToArray());
            PlaceBall(respawn.transform);
            FrameCamera();
        }

        // ---------- clean up what was built by hand ----------

        private void DisableOldContent()
        {
            foreach (GoalTrigger t in FindObjectsByType<GoalTrigger>(FindObjectsSortMode.None)) t.gameObject.SetActive(false);
            foreach (CheckpointTrigger t in FindObjectsByType<CheckpointTrigger>(FindObjectsSortMode.None)) t.gameObject.SetActive(false);
            foreach (HoleTrigger t in FindObjectsByType<HoleTrigger>(FindObjectsSortMode.None)) t.gameObject.SetActive(false);
            for (int i = 0; i < board.childCount; i++) board.GetChild(i).gameObject.SetActive(false);
        }

        // ---------- maze logic ----------

        private void GenerateMaze()
        {
            vWall = new bool[columns + 1, rows];
            hWall = new bool[columns, rows + 1];
            for (int c = 0; c <= columns; c++) for (int r = 0; r < rows; r++) vWall[c, r] = true;
            for (int c = 0; c < columns; c++) for (int r = 0; r <= rows; r++) hWall[c, r] = true;

            bool[,] visited = new bool[columns, rows];
            System.Random rng = new System.Random(seed);
            Stack<Vector2Int> stack = new Stack<Vector2Int>();
            visited[0, 0] = true;
            stack.Push(new Vector2Int(0, 0));

            while (stack.Count > 0)
            {
                Vector2Int cur = stack.Peek();
                List<Vector2Int> options = new List<Vector2Int>();
                foreach (Vector2Int d in Dirs)
                {
                    Vector2Int n = cur + d;
                    if (n.x >= 0 && n.x < columns && n.y >= 0 && n.y < rows && !visited[n.x, n.y]) options.Add(d);
                }
                if (options.Count == 0)
                {
                    stack.Pop();
                    continue;
                }
                Vector2Int dir = options[rng.Next(options.Count)];
                Vector2Int next = cur + dir;
                Carve(cur, dir);
                visited[next.x, next.y] = true;
                stack.Push(next);
            }
        }

        private void Carve(Vector2Int cell, Vector2Int dir)
        {
            if (dir.x == 1) vWall[cell.x + 1, cell.y] = false;
            else if (dir.x == -1) vWall[cell.x, cell.y] = false;
            else if (dir.y == 1) hWall[cell.x, cell.y + 1] = false;
            else hWall[cell.x, cell.y] = false;
        }

        private bool IsOpen(Vector2Int cell, Vector2Int dir)
        {
            int nx = cell.x + dir.x;
            int ny = cell.y + dir.y;
            if (nx < 0 || nx >= columns || ny < 0 || ny >= rows) return false;
            if (dir.x == 1) return !vWall[cell.x + 1, cell.y];
            if (dir.x == -1) return !vWall[cell.x, cell.y];
            if (dir.y == 1) return !hWall[cell.x, cell.y + 1];
            return !hWall[cell.x, cell.y];
        }

        private List<Vector2Int> FindPath(Vector2Int from, Vector2Int to)
        {
            Vector2Int[,] prev = new Vector2Int[columns, rows];
            bool[,] seen = new bool[columns, rows];
            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            queue.Enqueue(from);
            seen[from.x, from.y] = true;

            while (queue.Count > 0)
            {
                Vector2Int cur = queue.Dequeue();
                if (cur == to) break;
                foreach (Vector2Int d in Dirs)
                {
                    if (!IsOpen(cur, d)) continue;
                    Vector2Int n = cur + d;
                    if (seen[n.x, n.y]) continue;
                    seen[n.x, n.y] = true;
                    prev[n.x, n.y] = cur;
                    queue.Enqueue(n);
                }
            }

            List<Vector2Int> result = new List<Vector2Int>();
            Vector2Int at = to;
            while (at != from)
            {
                result.Add(at);
                at = prev[at.x, at.y];
            }
            result.Add(from);
            result.Reverse();
            return result;
        }

        private void ChooseCheckpoints()
        {
            int len = path.Count;
            int count = Mathf.Max(1, checkpointCount);
            for (int k = 0; k < count; k++)
            {
                float f = count == 1 ? 0.43f : (k + 1f) / (count + 1f);
                int idx = Mathf.Clamp(Mathf.FloorToInt(len * f), 1, len - 2);
                if (!checkpointIdx.Contains(idx)) checkpointIdx.Add(idx);
            }
            checkpointIdx.Sort();
        }

        private void ChooseHoles()
        {
            for (int k = 0; k < holeCount && k < HoleFractions.Length; k++)
            {
                int target = Mathf.FloorToInt(path.Count * HoleFractions[k]);
                foreach (int offset in Offsets)
                {
                    int i = target + offset;
                    if (i < 2 || i > path.Count - 3) continue;
                    if (checkpointIdx.Contains(i)) continue;
                    Vector2Int cell = path[i];
                    if (holes.ContainsKey(cell)) continue;
                    Vector2Int d1 = path[i] - path[i - 1];
                    Vector2Int d2 = path[i + 1] - path[i];
                    if (d1 != d2) continue; // only straight corridor cells, so a lane stays free

                    HoleInfo info = new HoleInfo();
                    info.alongZ = d1.y != 0;
                    info.lowSide = ((cell.x + cell.y + k) % 2) == 0;
                    holes.Add(cell, info);
                    break;
                }
            }
        }

        private void ChooseIce()
        {
            for (int k = 0; k < iceCount && k < IceFractions.Length; k++)
            {
                int target = Mathf.FloorToInt(path.Count * IceFractions[k]);
                foreach (int offset in Offsets)
                {
                    int first = target + offset;
                    int last = first + Mathf.Max(1, iceLength) - 1;
                    if (first < 2 || last > path.Count - 3) continue;

                    bool free = true;
                    for (int i = first; i <= last; i++)
                    {
                        Vector2Int cell = path[i];
                        if (holes.ContainsKey(cell) || iceCells.Contains(cell) || checkpointIdx.Contains(i)) free = false;
                    }
                    if (!free) continue;

                    for (int i = first; i <= last; i++) iceCells.Add(path[i]);
                    break;
                }
            }
        }

        // ---------- geometry ----------

        private Vector3 CellCenter(Vector2Int cell, float y)
        {
            return new Vector3(origin.x + (cell.x + 0.5f) * cellSize, y, origin.y + (cell.y + 0.5f) * cellSize);
        }

        private void BuildFloor()
        {
            for (int r = 0; r < rows; r++)
            {
                int runStart = -1;
                for (int c = 0; c <= columns; c++)
                {
                    Vector2Int cell = new Vector2Int(c, r);
                    bool isHole = c < columns && holes.ContainsKey(cell);
                    bool isIce = c < columns && iceCells.Contains(cell);
                    bool solid = c < columns && !isHole && !isIce;

                    if (solid && runStart < 0) runStart = c;
                    if (!solid && runStart >= 0)
                    {
                        AddFloor(origin.x + runStart * cellSize, origin.y + r * cellSize,
                                 origin.x + c * cellSize, origin.y + (r + 1) * cellSize);
                        runStart = -1;
                    }
                    if (isHole) AddHoleFloor(cell, holes[cell]);
                    if (isIce)
                    {
                        float ix = origin.x + c * cellSize;
                        float iz = origin.y + r * cellSize;
                        AddFloor(ix, iz, ix + cellSize, iz + cellSize, GetIceMaterial(), IceColor);
                    }
                }
            }
        }

        private void AddHoleFloor(Vector2Int cell, HoleInfo info)
        {
            float s = cellSize;
            float hs = holeSize;
            float x0 = origin.x + cell.x * s;
            float z0 = origin.y + cell.y * s;
            float x1 = x0 + s;
            float z1 = z0 + s;
            float mid = (s - hs) * 0.5f;

            if (info.alongZ)
            {
                float zc0 = z0 + mid;
                float zc1 = zc0 + hs;
                if (info.lowSide)
                {
                    AddFloor(x0 + hs, z0, x1, z1);
                    AddFloor(x0, z0, x0 + hs, zc0);
                    AddFloor(x0, zc1, x0 + hs, z1);
                }
                else
                {
                    AddFloor(x0, z0, x1 - hs, z1);
                    AddFloor(x1 - hs, z0, x1, zc0);
                    AddFloor(x1 - hs, zc1, x1, z1);
                }
            }
            else
            {
                float xc0 = x0 + mid;
                float xc1 = xc0 + hs;
                if (info.lowSide)
                {
                    AddFloor(x0, z0 + hs, x1, z1);
                    AddFloor(x0, z0, xc0, z0 + hs);
                    AddFloor(xc1, z0, x1, z0 + hs);
                }
                else
                {
                    AddFloor(x0, z0, x1, z1 - hs);
                    AddFloor(x0, z1 - hs, xc0, z1);
                    AddFloor(xc1, z1 - hs, x1, z1);
                }
            }
        }

        private void AddFloor(float x0, float z0, float x1, float z1)
        {
            AddFloor(x0, z0, x1, z1, null, floorColor);
        }

        private PhysicsMaterial GetIceMaterial()
        {
            if (iceMaterial == null)
            {
                iceMaterial = new PhysicsMaterial("Ice");
                iceMaterial.dynamicFriction = 0.02f;
                iceMaterial.staticFriction = 0.02f;
                iceMaterial.bounciness = 0f;
                iceMaterial.frictionCombine = PhysicsMaterialCombine.Minimum;
                iceMaterial.bounceCombine = PhysicsMaterialCombine.Minimum;
            }
            return iceMaterial;
        }

        private void AddFloor(float x0, float z0, float x1, float z1, PhysicsMaterial material, Color color)
        {
            const float overlap = 0.04f;
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Floor";
            go.transform.SetParent(root, false);
            go.transform.localPosition = new Vector3((x0 + x1) * 0.5f, FloorTop - FloorThickness * 0.5f, (z0 + z1) * 0.5f);
            go.transform.localScale = new Vector3(x1 - x0 + overlap, FloorThickness, z1 - z0 + overlap);
            if (material != null && go.TryGetComponent(out Collider floorCollider)) floorCollider.sharedMaterial = material;
            Paint(go, color);
        }

        private void BuildWalls()
        {
            float y = FloorTop + wallHeight * 0.5f;

            for (int r = 0; r <= rows; r++)
            {
                int runStart = -1;
                for (int c = 0; c <= columns; c++)
                {
                    bool w = c < columns && hWall[c, r];
                    if (w && runStart < 0) runStart = c;
                    if (!w && runStart >= 0)
                    {
                        float len = (c - runStart) * cellSize + wallThickness;
                        float cx = origin.x + (runStart + c) * 0.5f * cellSize;
                        AddWall(new Vector3(cx, y, origin.y + r * cellSize), new Vector3(len, wallHeight, wallThickness));
                        runStart = -1;
                    }
                }
            }

            for (int c = 0; c <= columns; c++)
            {
                int runStart = -1;
                for (int r = 0; r <= rows; r++)
                {
                    bool w = r < rows && vWall[c, r];
                    if (w && runStart < 0) runStart = r;
                    if (!w && runStart >= 0)
                    {
                        float len = (r - runStart) * cellSize + wallThickness;
                        float cz = origin.y + (runStart + r) * 0.5f * cellSize;
                        AddWall(new Vector3(origin.x + c * cellSize, y, cz), new Vector3(wallThickness, wallHeight, len));
                        runStart = -1;
                    }
                }
            }
        }

        private void AddWall(Vector3 localPosition, Vector3 size)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Wall";
            go.transform.SetParent(root, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = size;
            Paint(go, wallColor);
        }

        // ---------- spawn, checkpoints, goal, fall zone ----------

        private List<Transform> BuildZones()
        {
            GameObject spawn = new GameObject("SpawnPoint");
            spawn.transform.SetParent(root, false);
            spawn.transform.localPosition = CellCenter(path[0], FloorTop);
            spawnPoint = spawn.transform;

            GameObject goal = MakeZone("Goal", CellCenter(path[path.Count - 1], FloorTop), 1.2f, GoalColor);
            goal.AddComponent<GoalTrigger>();

            List<Transform> checkpoints = new List<Transform>();
            for (int k = 0; k < checkpointIdx.Count; k++)
            {
                GameObject zone = MakeZone("Checkpoint_" + k, CellCenter(path[checkpointIdx[k]], FloorTop), 1f, CheckpointColor);
                CheckpointTrigger trigger = zone.AddComponent<CheckpointTrigger>();
                trigger.SetIndex(k);
                checkpoints.Add(zone.transform);
            }
            return checkpoints;
        }

        private GameObject MakeZone(string zoneName, Vector3 localCenter, float size, Color color)
        {
            GameObject zone = new GameObject(zoneName);
            zone.transform.SetParent(root, false);
            zone.transform.localPosition = localCenter;

            BoxCollider box = zone.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(size, 1.5f, size);
            box.center = new Vector3(0f, 0.75f, 0f);

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(visual.GetComponent<Collider>());
            visual.name = "Marker";
            visual.transform.SetParent(zone.transform, false);
            visual.transform.localPosition = new Vector3(0f, 0.03f, 0f);
            visual.transform.localScale = new Vector3(size, 0.06f, size);
            Paint(visual, color);
            return zone;
        }

        private void BuildFallZone()
        {
            float extent = Mathf.Max(columns, rows) * cellSize * 0.5f;
            float y = -(extent * Mathf.Sin(15f * Mathf.Deg2Rad) + 2f);

            GameObject zone = new GameObject("FallZone");
            zone.transform.position = board.position + new Vector3(0f, y, 0f);
            BoxCollider box = zone.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(columns * cellSize + 10f, 1f, rows * cellSize + 10f);
            zone.AddComponent<HoleTrigger>();
        }

        private void PlaceBall(Transform ball)
        {
            Vector3 position = spawnPoint.position + Vector3.up * 0.5f;
            ball.position = position;

            if (ball.TryGetComponent(out Rigidbody body))
            {
                body.mass = ballMass;
                body.linearDamping = ballLinearDamping;
                body.angularDamping = ballAngularDamping;
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                body.interpolation = RigidbodyInterpolation.Interpolate;
                body.maxDepenetrationVelocity = ballMaxDepenetration;
                body.solverIterations = ballSolverIterations;
                body.solverVelocityIterations = ballSolverVelocityIterations;
                body.position = position;
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            if (ball.TryGetComponent(out Collider col))
            {
                PhysicsMaterial material = new PhysicsMaterial("BallNoBounce");
                material.bounciness = 0f;
                material.bounceCombine = PhysicsMaterialCombine.Minimum;
                material.dynamicFriction = ballFriction;
                material.staticFriction = ballFriction;
                material.frictionCombine = PhysicsMaterialCombine.Average;
                col.sharedMaterial = material;
            }

            AddTrail(ball);
        }

        private void AddTrail(Transform ball)
        {
            if (ball.TryGetComponent(out TrailRenderer existing)) return;

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) return; // no trail rather than an error

            TrailRenderer trail = ball.gameObject.AddComponent<TrailRenderer>();
            trail.time = 0.5f;
            trail.startWidth = 0.3f;
            trail.endWidth = 0f;
            trail.minVertexDistance = 0.05f;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.material = new Material(shader);
            trail.startColor = trailColor;
            trail.endColor = new Color(trailColor.r, trailColor.g, trailColor.b, 0f);
        }

        private void FrameCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                Debug.LogError($"{name}: MazeBuilder found no camera tagged MainCamera.", this);
                return;
            }

            float w = columns * cellSize;
            float h = rows * cellSize;
            Vector3 center = board.position;

            if (cam.orthographic)
            {
                cam.orthographicSize = Mathf.Max(h * 0.5f + 1f, (w * 0.5f + 1f) / Mathf.Max(cam.aspect, 0.5f));
            }

            float tanHalf = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float distH = (h * 0.5f + 1f) / tanHalf;
            float distW = (w * 0.5f + 1f) / (tanHalf * Mathf.Max(cam.aspect, 0.5f));
            float dist = Mathf.Max(distH, distW) * 1.1f;

            Vector3 dir = new Vector3(0f, Mathf.Cos(25f * Mathf.Deg2Rad), -Mathf.Sin(25f * Mathf.Deg2Rad));
            cam.transform.position = center + dir * dist;
            cam.transform.LookAt(center);
        }

        private static void Paint(GameObject go, Color color)
        {
            if (go.TryGetComponent(out Renderer rend)) rend.material.color = color;
        }
    }
}