using UnityEngine;
using System.Collections.Generic;

public class PlayerProgression : MonoBehaviour
{
    public int level = 1;
    public int experience = 0;
    public int skillPoints = 0;
    public int totalCredits = 0;
    public Dictionary<string, int> materials = new Dictionary<string, int>();
    public Dictionary<string, bool> unlockedAbilities = new Dictionary<string, bool>();

    private PlayerController player;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    public void AddExperience(int amount)
    {
        experience += amount;
        CheckLevelUp();
    }

    private void CheckLevelUp()
    {
        int xpForNextLevel = GetXPForLevel(level + 1);
        while (experience >= xpForNextLevel)
        {
            experience -= xpForNextLevel;
            LevelUp();
            xpForNextLevel = GetXPForLevel(level + 1);
        }
    }

    private int GetXPForLevel(int lvl)
    {
        return 100 + (lvl - 1) * 50 + (lvl - 1) * (lvl - 1) * 10;
    }

    private void LevelUp()
    {
        level++;
        skillPoints += 3;

        var classDef = DataLoader.GetClass(player.currentClassId);
        if (classDef != null)
        {
            player.stats.maxHealth += classDef.baseStats.health / 4;
            player.stats.currentHealth = player.stats.maxHealth;
            player.stats.armor += classDef.baseStats.armor / 10;
            player.stats.damage += classDef.baseStats.damage / 5;
        }

        UnlockAbilitiesForLevel(level);
        player.RecalculateStats();

        Debug.Log($"Level Up! Now level {level}. Skill points: {skillPoints}");
    }

    private void UnlockAbilitiesForLevel(int lvl)
    {
        var classDef = DataLoader.GetClass(player.currentClassId);
        if (classDef == null) return;

        foreach (var ability in classDef.activeAbilities)
        {
            int reqLevel = GetAbilityUnlockLevel(ability.id);
            if (lvl >= reqLevel)
                unlockedAbilities[ability.id] = true;
        }

        foreach (var ability in classDef.passiveAbilities)
        {
            int reqLevel = GetAbilityUnlockLevel(ability.id);
            if (lvl >= reqLevel)
                unlockedAbilities[ability.id] = true;
        }
    }

    private int GetAbilityUnlockLevel(string abilityId)
    {
        switch (abilityId)
        {
            case "shield_bash": case "multishot": case "heal": case "backstab": return 1;
            case "whirlwind": case "explosive_arrow": case "smite": case "smoke_bomb": return 5;
            case "charge": case "evasive_roll": case "blessing": case "poison_blade": return 10;
            case "iron_skin": case "hawk_eye": case "divine_favor": case "shadow_step": return 1;
            case "berserker": case "critical_focus": case "holy_aura": case "venom_mastery": return 3;
            case "veteran": case "wind_walker": case "martyr": case "opportunist": return 8;
            default: return 1;
        }
    }

    public void AddCredits(int amount)
    {
        totalCredits += amount;
    }

    public void SpendCredits(int amount)
    {
        totalCredits = Mathf.Max(0, totalCredits - amount);
    }

    public void AddMaterial(string materialId, int amount)
    {
        if (materials.ContainsKey(materialId))
            materials[materialId] += amount;
        else
            materials[materialId] = amount;
    }

    public bool HasMaterial(string materialId, int amount)
    {
        return materials.ContainsKey(materialId) && materials[materialId] >= amount;
    }

    public void SpendMaterial(string materialId, int amount)
    {
        if (materials.ContainsKey(materialId))
            materials[materialId] = Mathf.Max(0, materials[materialId] - amount);
    }

    public void SpendSkillPoint(string abilityId)
    {
        if (skillPoints > 0 && unlockedAbilities.ContainsKey(abilityId))
        {
            skillPoints--;
            Debug.Log($"Unlocked {abilityId}");
        }
    }
}