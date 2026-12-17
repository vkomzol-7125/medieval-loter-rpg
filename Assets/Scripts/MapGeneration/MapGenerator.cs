using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public enum MissionType
{
    Dungeon,
    OpenWorld
}

[Serializable]
public class MissionData
{
    public string missionId;
    public string displayName;
    public MissionType type;
    public int recommendedLevel;
    public string biome;
    public int minRooms;
    public int maxRooms;
    public List<string> possibleRewards;
    public string[] enemyTypes;
}

[Serializable]
public class MissionDatabase
{
    public MissionData[] missions;
}

public class MapGenerator : MonoBehaviour
{
    [Header("Dungeon Generation")]
    public GameObject[] roomPrefabs;
    public GameObject[] corridorPrefabs;
    public GameObject entrancePrefab;
    public GameObject exitPrefab;
    public int minRoomSize = 10;
    public int maxRoomSize = 20;
    public float roomSpacing = 2f;

    [Header("Open World Generation")]
    public GameObject[] biomeTilePrefabs;
    public GameObject[] encounterPrefabs;
    public int worldWidth = 100;
    public int worldHeight = 100;
    public int encounterCount = 15;

    [Header("References")]
    public Transform mapContainer;
    public MissionDatabase missionDB;

    private Dictionary<Vector2Int, GameObject> placedRooms = new Dictionary<Vector2Int, GameObject>();
    private List<Vector2Int> roomPositions = new List<Vector2Int>();

    public GameObject GenerateMission(string missionId)
    {
        var mission = GetMission(missionId);
        if (mission == null) return null;

        GameObject missionRoot = new GameObject($"Mission_{missionId}");
        missionRoot.transform.SetParent(mapContainer);

        mapContainer = missionRoot.transform;

        if (mission.type == MissionType.Dungeon)
            return GenerateDungeon(mission, missionRoot);
        else
            return GenerateOpenWorld(mission, missionRoot);
    }

    private GameObject GenerateDungeon(MissionData mission, GameObject root)
    {
        placedRooms.Clear();
        roomPositions.Clear();

        int roomCount = Random.Range(mission.minRooms, mission.maxRooms + 1);
        Vector2Int currentPos = Vector2Int.zero;

        GameObject entrance = Instantiate(entrancePrefab, Vector3.zero, Quaternion.identity, root.transform);
        entrance.name = "Entrance";
        placedRooms[currentPos] = entrance;
        roomPositions.Add(currentPos);

        List<Vector2Int> directions = new List<Vector2Int>
        {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
        };

        for (int i = 1; i < roomCount; i++)
        {
            var validPositions = GetValidAdjacentPositions(currentPos, directions);
            if (validPositions.Count == 0) break;

            currentPos = validPositions[Random.Range(0, validPositions.Count)];
            PlaceRoom(currentPos, root, i == roomCount - 1);
            roomPositions.Add(currentPos);

            ConnectRooms(roomPositions[roomPositions.Count - 2], currentPos, root);
        }

        SpawnEnemiesInDungeon(mission, root);
        SpawnLootInDungeon(root);

        return root;
    }

    private List<Vector2Int> GetValidAdjacentPositions(Vector2Int pos, List<Vector2Int> directions)
    {
        List<Vector2Int> valid = new List<Vector2Int>();
        foreach (var dir in directions)
        {
            Vector2Int newPos = pos + dir * 3;
            if (!placedRooms.ContainsKey(newPos) && !IsTooClose(newPos))
                valid.Add(newPos);
        }
        return valid;
    }

    private bool IsTooClose(Vector2Int pos)
    {
        foreach (var existing in roomPositions)
        {
            if (Vector2Int.Distance(existing, pos) < 3) return true;
        }
        return false;
    }

    private void PlaceRoom(Vector2Int gridPos, GameObject root, bool isExit)
    {
        GameObject prefab = isExit ? exitPrefab : roomPrefabs[Random.Range(0, roomPrefabs.Length)];
        Vector3 worldPos = new Vector3(gridPos.x * 30f, gridPos.y * 30f, 0);
        GameObject room = Instantiate(prefab, worldPos, Quaternion.identity, root.transform);
        room.name = $"Room_{gridPos.x}_{gridPos.y}";
        placedRooms[gridPos] = room;
    }

    private void ConnectRooms(Vector2Int from, Vector2Int to, GameObject root)
    {
        Vector2Int diff = to - from;
        int steps = Mathf.Max(Mathf.Abs(diff.x), Mathf.Abs(diff.y)) / 3;

        Vector2Int current = from;
        for (int i = 0; i < steps; i++)
        {
            Vector2Int step = Vector2Int.zero;
            if (diff.x > 0) step.x = 1;
            else if (diff.x < 0) step.x = -1;
            if (diff.y > 0) step.y = 1;
            else if (diff.y < 0) step.y = -1;

            current += step * 3;
            if (!placedRooms.ContainsKey(current))
            {
                GameObject corridor = Instantiate(corridorPrefabs[Random.Range(0, corridorPrefabs.Length)],
                    new Vector3(current.x * 30f, current.y * 30f, 0), Quaternion.identity, root.transform);
                corridor.name = $"Corridor_{current.x}_{current.y}";
                placedRooms[current] = corridor;
            }
        }
    }

    private void SpawnEnemiesInDungeon(MissionData mission, GameObject root)
    {
        foreach (var room in placedRooms.Values)
        {
            if (room.name.Contains("Corridor")) continue;
            if (Random.value > 0.7f) continue;

            int enemyCount = Random.Range(1, 4);
            for (int i = 0; i < enemyCount; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 5f;
                Vector3 spawnPos = room.transform.position + (Vector3)offset;
                SpawnEnemy(mission.enemyTypes[Random.Range(0, mission.enemyTypes.Length)], spawnPos, root);
            }
        }
    }

    private void SpawnLootInDungeon(GameObject root)
    {
        foreach (var room in placedRooms.Values)
        {
            if (room.name.Contains("Corridor")) continue;
            if (Random.value > 0.3f) continue;

            Vector2 offset = Random.insideUnitCircle * 3f;
            Vector3 spawnPos = room.transform.position + (Vector3)offset;
            GameObject chest = new GameObject("LootChest");
            chest.transform.position = spawnPos;
            chest.transform.SetParent(root.transform);
            chest.AddComponent<LootChest>().Initialize();
        }
    }

    private GameObject GenerateOpenWorld(MissionData mission, GameObject root)
    {
        for (int x = 0; x < worldWidth; x++)
        {
            for (int y = 0; y < worldHeight; y++)
            {
                GameObject tile = Instantiate(biomeTilePrefabs[Random.Range(0, biomeTilePrefabs.Length)],
                    new Vector3(x * 10f, y * 10f, 0), Quaternion.identity, root.transform);
                tile.name = $"Tile_{x}_{y}";
            }
        }

        for (int i = 0; i < encounterCount; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(0, worldWidth * 10f),
                Random.Range(0, worldHeight * 10f),
                0
            );
            SpawnEnemy(mission.enemyTypes[Random.Range(0, mission.enemyTypes.Length)], pos, root);
        }

        return root;
    }

    private void SpawnEnemy(string enemyType, Vector3 position, GameObject root)
    {
        GameObject enemy = new GameObject(enemyType);
        enemy.transform.position = position;
        enemy.transform.SetParent(root.transform);
        var enemyComponent = enemy.AddComponent<Enemy>();
        Enemy.EnemyType type = ParseEnemyType(enemyType);
        enemyComponent.Initialize(type);
    }

    private Enemy.EnemyType ParseEnemyType(string enemyType)
    {
        string normalized = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(enemyType.ToLower().Replace("_", " ")).Replace(" ", "");
        try
        {
            return (Enemy.EnemyType)System.Enum.Parse(typeof(Enemy.EnemyType), normalized);
        }
        catch
        {
            Debug.LogWarning($"Unknown enemy type: {enemyType}, defaulting to Goblin");
            return Enemy.EnemyType.Goblin;
        }
    }

    private MissionData GetMission(string id)
    {
        if (missionDB == null) return null;
        return missionDB.missions.FirstOrDefault(m => m.missionId == id);
    }
}

[Serializable]
public class RoomData
{
    public Vector2Int gridPosition;
    public GameObject roomObject;
    public List<Vector2Int> connections;
}