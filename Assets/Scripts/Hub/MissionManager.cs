using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [Header("Mission Data")]
    public MissionDatabase missionDB;

    [Header("Map Generation")]
    public MapGenerator mapGenerator;

    [Header("Current Mission")]
    public MissionData currentMission;
    public bool isInMission = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (missionDB == null)
        {
            TextAsset json = Resources.Load<TextAsset>("Missions/mission_definitions");
            if (json != null)
                missionDB = JsonUtility.FromJson<MissionDatabase>(json.text);
        }
    }

    public MissionData GetMission(string id)
    {
        if (missionDB == null) return null;
        return missionDB.missions.Find(m => m.missionId == id);
    }

    public List<MissionData> GetAvailableMissions(int playerLevel)
    {
        if (missionDB == null) return new List<MissionData>();
        return missionDB.missions.FindAll(m => m.recommendedLevel <= playerLevel + 3);
    }

    public void StartMission(string missionId)
    {
        currentMission = GetMission(missionId);
        if (currentMission == null) return;

        isInMission = true;
        SceneManager.LoadScene("MissionScene");
    }

    public void CompleteMission(bool success)
    {
        isInMission = false;
        if (success)
        {
            GrantMissionRewards();
        }
        SceneManager.LoadScene("HubScene");
    }

    private void GrantMissionRewards()
    {
        var player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        if (player == null) return;

        var progression = player.GetComponent<PlayerProgression>();
        var inventory = player.GetComponent<PlayerInventory>();

        if (currentMission == null) return;

        int baseXP = 100 * currentMission.recommendedLevel;
        int baseCredits = 50 * currentMission.recommendedLevel;

        progression.AddExperience(baseXP);
        progression.AddCredits(baseCredits);

        foreach (var rewardId in currentMission.possibleRewards)
        {
            if (Random.value < 0.3f)
            {
                var item = LootSystem.GenerateInstancedItem(rewardId, currentMission.recommendedLevel);
                if (item != null) inventory.AddItem(item);
            }
        }

        foreach (var mat in GetMissionMaterials(currentMission))
        {
            int amount = Random.Range(1, 4);
            progression.AddMaterial(mat, amount);
            inventory.AddMaterial(mat, amount);
        }
    }

    private List<string> GetMissionMaterials(MissionData mission)
    {
        var materials = new List<string>();
        switch (mission.biome)
        {
            case "forest": materials.AddRange(new[] { "wood", "leather_scrap", "herb" }); break;
            case "caves": materials.AddRange(new[] { "iron_shard", "stone", "gem_dust" }); break;
            case "ruins": materials.AddRange(new[] { "ancient_scroll", "refined_steel", "mana_crystal" }); break;
            case "swamp": materials.AddRange(new[] { "poison_sac", "moss", "rotten_wood" }); break;
            case "mountains": materials.AddRange(new[] { "refined_steel", "ice_essence", "ore" }); break;
            case "volcano": materials.AddRange(new[] { "fire_essence", "dragon_scale", "refined_steel", "ore" }); break;
            default: materials.AddRange(new[] { "iron_shard", "leather_scrap" }); break;
        }
        return materials;
    }

    public void GenerateMissionMap()
    {
        if (mapGenerator != null && currentMission != null)
        {
            mapGenerator.GenerateMission(currentMission.missionId);
        }
    }
}