using UnityEngine;
using UnityEditor;
using System.IO;

public class CreatePrefabs
{
    [MenuItem("Tools/Create All Prefabs")]
    public static void CreateAllPrefabs()
    {
        string prefabPath = "Assets/Prefabs";
        CreateDirectory(prefabPath + "/Enemies");
        CreateDirectory(prefabPath + "/Loot");
        CreateDirectory(prefabPath + "/Rooms");
        CreateDirectory(prefabPath + "/Projectiles");

        CreateEnemyPrefabs();
        CreateLootPrefabs();
        CreateRoomPrefabs();
        CreateProjectilePrefabs();
        CreatePlayerPrefab();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("All prefabs created!");
    }

    static void CreateDirectory(string path)
    {
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
    }

    static GameObject CreateEnemy(string name, string spriteName, float hp, float dmg, float speed, float xp, Enemy.EnemyType type, string[] lootTable)
    {
        GameObject go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite(spriteName);
        sr.sortingOrder = 10;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;
        col.isTrigger = false;

        var enemy = go.AddComponent<Enemy>();
        enemy.enemyType = type;
        enemy.maxHealth = hp;
        enemy.damage = dmg;
        enemy.moveSpeed = speed;
        enemy.xpValue = xp;
        enemy.lootTable = lootTable;

        var ai = go.AddComponent<EnemyAI>();
        ai.detectionRange = 8f;
        ai.attackRange = 1.5f;
        ai.attackCooldown = 1.5f;

        string path = $"Assets/Prefabs/Enemies/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    static void CreateEnemyPrefabs()
    {
        CreateEnemy("Goblin", "goblin", 30f, 8f, 3f, 10, Enemy.EnemyType.Goblin, new[] { "iron_sword", "leather_armor" });
        CreateEnemy("Orc", "orc", 80f, 18f, 2.5f, 35, Enemy.EnemyType.Orc, new[] { "steel_sword", "chain_armor" });
        CreateEnemy("Skeleton", "skeleton", 40f, 12f, 3.5f, 20, Enemy.EnemyType.Skeleton, new[] { "iron_sword", "health_potion" });
        CreateEnemy("Bandit", "bandit", 50f, 15f, 4f, 25, Enemy.EnemyType.Bandit, new[] { "iron_bow", "leather_armor", "gold" });
        CreateEnemy("Wolf", "wolf", 35f, 10f, 5f, 15, Enemy.EnemyType.Wolf, new[] { "health_potion" });
        CreateEnemy("Troll", "troll", 150f, 25f, 2f, 75, Enemy.EnemyType.Troll, new[] { "health_potion", "mana_potion", "plate_armor" });
        CreateEnemy("Necromancer", "necromancer", 60f, 20f, 2.5f, 50, Enemy.EnemyType.Necromancer, new[] { "staff", "mana_potion" });
        CreateEnemy("Drake", "drake", 120f, 30f, 3f, 60, Enemy.EnemyType.Drake, new[] { "steel_sword", "health_potion", "gold" });
        CreateEnemy("Golem", "golem", 200f, 35f, 1.5f, 100, Enemy.EnemyType.Golem, new[] { "plate_armor", "great_sword", "gold" });
        CreateEnemy("Spider", "spider", 25f, 8f, 4f, 12, Enemy.EnemyType.Spider, new[] { "dagger", "poison_potion" });
        CreateEnemy("Spirit", "spirit", 45f, 15f, 4f, 30, Enemy.EnemyType.Spirit, new[] { "mana_potion", "robe" });
        CreateEnemy("BossDragon", "boss_dragon", 500f, 50f, 3f, 500, Enemy.EnemyType.Boss, new[] { "dragon_sword", "dragon_armor", "legendary_mod" });
    }

    static void CreateLootPrefabs()
    {
        GameObject chest = new GameObject("LootChest");
        var sr = chest.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("chest_closed");
        sr.sortingOrder = 5;

        var col = chest.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 1f);
        col.isTrigger = true;

        chest.AddComponent<LootChest>();

        string chestPath = "Assets/Prefabs/Loot/LootChest.prefab";
        PrefabUtility.SaveAsPrefabAsset(chest, chestPath);
        Object.DestroyImmediate(chest);

        GameObject drop = new GameObject("WorldItemDrop");
        var dropSr = drop.AddComponent<SpriteRenderer>();
        dropSr.sprite = LoadSprite("ui_slot");
        dropSr.sortingOrder = 8;
        dropSr.color = new Color(1, 1, 1, 0.5f);

        var dropCol = drop.AddComponent<CircleCollider2D>();
        dropCol.radius = 0.3f;
        dropCol.isTrigger = true;

        drop.AddComponent<WorldItemDrop>();

        string dropPath = "Assets/Prefabs/Loot/WorldItemDrop.prefab";
        PrefabUtility.SaveAsPrefabAsset(drop, dropPath);
        Object.DestroyImmediate(drop);
    }

    static void CreateRoomPrefabs()
    {
        CreateRoomTilemap("Room_Small", 10, 8, "room_floor", "room_wall");
        CreateRoomTilemap("Room_Medium", 14, 10, "room_floor", "room_wall");
        CreateRoomTilemap("Room_Large", 18, 14, "room_floor", "room_wall");
        CreateRoomTilemap("Room_Boss", 22, 18, "room_floor", "room_wall");
        CreateRoomTilemap("Corridor_Horizontal", 12, 3, "corridor_floor", "corridor_wall");
        CreateRoomTilemap("Corridor_Vertical", 3, 12, "corridor_floor", "corridor_wall");
    }

    static void CreateRoomTilemap(string name, int width, int height, string floorSprite, string wallSprite)
    {
        GameObject go = new GameObject(name);
        var grid = go.AddComponent<Grid>();
        grid.cellSize = new Vector3(1, 1, 0);

        GameObject floorObj = new GameObject("Floor");
        floorObj.transform.SetParent(go.transform);
        var floorTilemap = floorObj.AddComponent<Tilemap>();
        var floorRenderer = floorObj.AddComponent<TilemapRenderer>();
        floorRenderer.sortingOrder = 0;

        GameObject wallObj = new GameObject("Walls");
        wallObj.transform.SetParent(go.transform);
        var wallTilemap = wallObj.AddComponent<Tilemap>();
        var wallRenderer = wallObj.AddComponent<TilemapRenderer>();
        wallRenderer.sortingOrder = 1;

        TileBase floorTile = CreateTile(floorSprite);
        TileBase wallTile = CreateTile(wallSprite);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                bool isWall = x == 0 || x == width - 1 || y == 0 || y == height - 1;
                if (isWall)
                    wallTilemap.SetTile(pos, wallTile);
                else
                    floorTilemap.SetTile(pos, floorTile);
            }
        }

        var col = go.AddComponent<TilemapCollider2D>();

        string path = $"Assets/Prefabs/Rooms/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }

    static TileBase CreateTile(string spriteName)
    {
        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = LoadSprite(spriteName);
        return tile;
    }

    static void CreateProjectilePrefabs()
    {
        CreateProjectile("Arrow", "projectile_arrow", 20f, 10f, false);
        CreateProjectile("Fireball", "projectile_fireball", 15f, 25f, true, 2f);
        CreateProjectile("MagicMissile", "projectile_magic", 25f, 15f, false);
        CreateProjectile("PoisonDart", "projectile_poison", 18f, 12f, false);
        CreateProjectile("IceShard", "projectile_ice", 22f, 18f, false);
        CreateProjectile("LightningBolt", "projectile_lightning", 30f, 20f, true, 1.5f);
    }

    static void CreateProjectile(string name, string spriteName, float speed, float damage, bool explosive = false, float explosionRadius = 0f)
    {
        GameObject go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite(spriteName);
        sr.sortingOrder = 15;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.15f;
        col.isTrigger = true;

        var projectile = go.AddComponent<Projectile>();
        projectile.speed = speed;
        projectile.damage = damage;
        projectile.explosive = explosive;
        projectile.explosionRadius = explosionRadius;
        projectile.lifetime = 5f;

        string path = $"Assets/Prefabs/Projectiles/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }

    static void CreatePlayerPrefab()
    {
        GameObject go = new GameObject("Player");
        go.tag = "Player";

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("player");
        sr.sortingOrder = 20;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        var col = go.AddComponent<CapsuleCollider2D>();
        col.size = new Vector2(0.6f, 1f);
        col.direction = CapsuleDirection2D.Vertical;

        GameObject weaponPivot = new GameObject("WeaponPivot");
        weaponPivot.transform.SetParent(go.transform);
        weaponPivot.transform.localPosition = new Vector3(0.5f, 0, 0);

        var weaponSr = weaponPivot.AddComponent<SpriteRenderer>();
        weaponSr.sprite = LoadSprite("weapon_iron_sword");
        weaponSr.sortingOrder = 21;

        go.AddComponent<PlayerController>();
        go.AddComponent<AbilitySystem>();
        go.AddComponent<PlayerProgression>();
        go.AddComponent<PlayerInventory>();

        var input = go.AddComponent<PlayerInput>();
        input.defaultActionMap = "Player";

        string path = "Assets/Prefabs/Player.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }

    static Sprite LoadSprite(string name)
    {
        string path = $"Assets/Art/Placeholders/{name}.png";
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}