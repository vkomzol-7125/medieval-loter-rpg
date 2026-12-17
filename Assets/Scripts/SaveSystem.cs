using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    private string savePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Path.Combine(Application.persistentDataPath, "save.json");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveGame()
    {
        var player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        if (player == null) return;

        var saveData = new PlayerSaveData
        {
            playerName = "Player",
            classId = player.currentClassId,
            level = player.GetComponent<PlayerProgression>().level,
            experience = player.GetComponent<PlayerProgression>().experience,
            skillPoints = player.GetComponent<PlayerProgression>().skillPoints,
            currentHealth = player.stats.currentHealth,
            maxHealth = player.stats.maxHealth,
            credits = player.GetComponent<PlayerInventory>().credits,
            currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
            position = new SerializableVector3(player.transform.position)
        };

        var inventory = player.GetComponent<PlayerInventory>();
        saveData.items = new List<InstancedItem>(inventory.items);
        saveData.mods = new List<InstancedMod>(inventory.mods);

        var progression = player.GetComponent<PlayerProgression>();
        saveData.materials = new Dictionary<string, int>(progression.materials);
        saveData.unlockedAbilities = new Dictionary<string, bool>(progression.unlockedAbilities);

        if (player.equippedWeapon != null)
            saveData.equippedWeapon = player.equippedWeapon;
        if (player.equippedArmor != null)
            saveData.equippedArmor = player.equippedArmor;
        if (player.equippedAccessory != null)
            saveData.equippedAccessory = player.equippedAccessory;

        string json = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(savePath, json);
        Debug.Log($"Game saved to {savePath}");
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save file found");
            return;
        }

        string json = File.ReadAllText(savePath);
        var saveData = JsonUtility.FromJson<PlayerSaveData>(json);

        var player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        if (player == null) return;

        player.currentClassId = saveData.classId;
        player.LoadClass(saveData.classId);

        var progression = player.GetComponent<PlayerProgression>();
        progression.level = saveData.level;
        progression.experience = saveData.experience;
        progression.skillPoints = saveData.skillPoints;
        progression.materials = saveData.materials ?? new Dictionary<string, int>();
        progression.unlockedAbilities = saveData.unlockedAbilities ?? new Dictionary<string, bool>();

        var inventory = player.GetComponent<PlayerInventory>();
        inventory.items = saveData.items ?? new List<InstancedItem>();
        inventory.mods = saveData.mods ?? new List<InstancedMod>();
        inventory.credits = saveData.credits;

        if (saveData.equippedWeapon != null)
            player.EquipWeapon(saveData.equippedWeapon);
        if (saveData.equippedArmor != null)
            player.EquipArmor(saveData.equippedArmor);
        if (saveData.equippedAccessory != null)
            player.EquipAccessory(saveData.equippedAccessory);

        player.stats.currentHealth = saveData.currentHealth;
        player.stats.maxHealth = saveData.maxHealth;

        player.RecalculateStats();
        progression.UnlockAbilitiesForLevel(saveData.level);

        if (!string.IsNullOrEmpty(saveData.currentScene) && saveData.currentScene != "HubScene")
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(saveData.currentScene);
        }
        else
        {
            player.transform.position = saveData.position.ToVector3();
        }

        Debug.Log("Game loaded successfully");
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Save deleted");
        }
    }

    public bool HasSave()
    {
        return File.Exists(savePath);
    }
}

[System.Serializable]
public class SerializableVector3
{
    public float x, y, z;

    public SerializableVector3(Vector3 v)
    {
        x = v.x; y = v.y; z = v.z;
    }

    public Vector3 ToVector3() => new Vector3(x, y, z);
}