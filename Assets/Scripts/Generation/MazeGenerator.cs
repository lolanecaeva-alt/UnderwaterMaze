using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Размеры лабиринта")]
    public int width = 15;
    public int height = 29;

    [Header("Визуализация")]
    public GameObject wallPrefab;
    public GameObject floorPrefab;
    public Transform mazeParent;
    public GameObject decorationPrefab;

    [Header("Враги и Бонусы")]
    public GameObject enemyPrefab;
    public GameObject collectiblePrefab;
    public GameObject bubblePrefab;
    [Range(0, 100)] public int enemySpawnChance = 10;
    [Range(0, 100)] public int collectibleSpawnChance = 15;
    [Range(0, 100)] public int bubbleSpawnChance = 15;
    [Range(0, 100)] public int decorationChance = 30;

    [HideInInspector] public Vector2 playerSpawnPoint;

    private int[,] grid;

    public void GenerateMaze()
    {
        grid = new int[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                grid[x, y] = 0;

        int startX = 1, startY = 1;
        grid[startX, startY] = 1;

        System.Random rand = new System.Random();
        System.Collections.Generic.Stack<Vector2Int> stack = new System.Collections.Generic.Stack<Vector2Int>();
        stack.Push(new Vector2Int(startX, startY));
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();
            System.Collections.Generic.List<Vector2Int> neighbors = new System.Collections.Generic.List<Vector2Int>();

            foreach (Vector2Int dir in directions)
            {
                int nx = current.x + dir.x * 2;
                int ny = current.y + dir.y * 2;
                if (nx > 0 && nx < width - 1 && ny > 0 && ny < height - 1 && grid[nx, ny] == 0)
                    neighbors.Add(new Vector2Int(nx, ny));
            }

            if (neighbors.Count > 0)
            {
                Vector2Int next = neighbors[rand.Next(neighbors.Count)];
                grid[(current.x + next.x) / 2, (current.y + next.y) / 2] = 1;
                grid[next.x, next.y] = 1;
                stack.Push(next);
            }
            else stack.Pop();
        }

        int exitX;
        do { exitX = rand.Next(1, width - 1); } while (grid[exitX, height - 1] == 1);
        grid[exitX, height - 1] = 1;

        // --- ОЧИСТКА ВЫХОДА ---
        // Прорубаем проход прямо под выходом, чтобы туда можно было заплыть
        if (grid[exitX, height - 2] == 0)
        {
            grid[exitX, height - 2] = 1;
        }

        int spawnX;
        do { spawnX = rand.Next(1, width - 1); } while (grid[spawnX, 1] == 0);
        playerSpawnPoint = new Vector2(spawnX, 1);

        DrawMaze();
    }

    void DrawMaze()
    {
        if (mazeParent != null)
        {
            foreach (Transform child in mazeParent)
                if (child.name.Contains("Wall_") || child.name.Contains("Floor_") || child.name.Contains("Enemy_") || child.name.Contains("Bonus_") || child.name.Contains("Bubble_") || child.name.Contains("Deco_"))
                    Destroy(child.gameObject);
        }

        System.Random rand = new System.Random();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject prefabToSpawn = (grid[x, y] == 1) ? floorPrefab : wallPrefab;
                if (prefabToSpawn != null)
                {
                    GameObject obj = Instantiate(prefabToSpawn, new Vector3(x, y, 0), Quaternion.identity);
                    obj.name = (grid[x, y] == 1) ? $"Floor_{x}_{y}" : $"Wall_{x}_{y}";
                    if (mazeParent != null) obj.transform.SetParent(mazeParent);
                }

                bool isDeadEnd = false;
                if (grid[x, y] == 1)
                {
                    int wallsCount = 0;
                    if (y + 1 >= height || grid[x, y + 1] == 0) wallsCount++;
                    if (y - 1 < 0 || grid[x, y - 1] == 0) wallsCount++;
                    if (x - 1 < 0 || grid[x - 1, y] == 0) wallsCount++;
                    if (x + 1 >= width || grid[x + 1, y] == 0) wallsCount++;
                    if (wallsCount == 3) isDeadEnd = true;
                }

                if (isDeadEnd && decorationPrefab != null && rand.Next(0, 100) < decorationChance)
                {
                    GameObject deco = Instantiate(decorationPrefab, new Vector3(x, y, 0), Quaternion.identity);
                    deco.name = $"Deco_{x}_{y}";
                    if (mazeParent != null) deco.transform.SetParent(mazeParent);
                }
                else if (grid[x, y] == 1 && !(x == (int)playerSpawnPoint.x && y == 1))
                {
                    if (enemyPrefab != null && rand.Next(0, 100) < enemySpawnChance)
                    {
                        GameObject enemy = Instantiate(enemyPrefab, new Vector3(x, y, 0), Quaternion.identity);
                        enemy.name = $"Enemy_{x}_{y}";
                        if (mazeParent != null) enemy.transform.SetParent(mazeParent);
                    }
                    else if (collectiblePrefab != null && rand.Next(0, 100) < collectibleSpawnChance)
                    {
                        GameObject bonus = Instantiate(collectiblePrefab, new Vector3(x, y, 0), Quaternion.identity);
                        bonus.name = $"Bonus_{x}_{y}";
                        if (mazeParent != null) bonus.transform.SetParent(mazeParent);
                    }
                    else if (bubblePrefab != null && rand.Next(0, 100) < bubbleSpawnChance)
                    {
                        GameObject bubble = Instantiate(bubblePrefab, new Vector3(x, y, 0), Quaternion.identity);
                        bubble.name = $"Bubble_{x}_{y}";
                        if (mazeParent != null) bubble.transform.SetParent(mazeParent);
                    }
                }
            }
        }
    }
}