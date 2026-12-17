using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ClassDefinition
{
    public string id;
    public string displayName;
    public string description;
    public BaseStats baseStats;
    public AbilityDefinition[] activeAbilities;
    public AbilityDefinition[] passiveAbilities;
}

[Serializable]
public class BaseStats
{
    public int health;
    public int armor;
    public int damage;
    public float critChance;
    public float moveSpeed;
}

[Serializable]
public class AbilityDefinition
{
    public string id;
    public string name;
    public float cooldown;
    public string description;
}

[Serializable]
public class ClassDatabase
{
    public ClassDefinition[] classes;
}

[Serializable]
public class ModDefinition
{
    public string id;
    public string name;
    public string description;
    public string effectType;
    public string element;
    public float baseMagnitude;
    public float magnitudePerRank;
    public int maxRank;
    public string rarity;
    public string socketType;
    public string polarity;
    public UpgradeCost upgradeCost;
}

[Serializable]
public class UpgradeCost
{
    public int credits;
    public Dictionary<string, int> materials;
}

[Serializable]
public class ModDatabase
{
    public ModDefinition[] mods;
    public PolarityDefinition[] polarities;
    public string[] socketTypes;
}

[Serializable]
public class PolarityDefinition
{
    public string id;
    public string color;
}

[Serializable]
public class ItemDefinition
{
    public string id;
    public string name;
    public string type;
    public string weaponType;
    public string armorType;
    public string rarity;
    public int baseDamage;
    public float attackSpeed;
    public float critChance;
    public float critDamage;
    public int baseArmor;
    public int healthBonus;
    public int modSlots;
    public string[] polaritySlots;
    public int levelRequirement;
    public string icon;
    public string uniqueEffect;
}

[Serializable]
public class ItemDatabase
{
    public ItemDefinition[] items;
    public Dictionary<string, string> rarityColors;
}

[Serializable]
public class InstancedMod
{
    public string modId;
    public int currentRank;
    public float currentMagnitude;

    public float GetMagnitude(ModDefinition def)
    {
        return def.baseMagnitude + (currentRank * def.magnitudePerRank);
    }
}

[Serializable]
public class InstancedItem
{
    public string itemId;
    public int currentLevel;
    public InstancedMod[] socketedMods;
    public int experience;
}

[Serializable]
public class PlayerSaveData
{
    public string selectedClassId;
    public int level;
    public int experience;
    public int skillPoints;
    public BaseStats currentStats;
    public InstancedItem equippedWeapon;
    public InstancedItem equippedArmor;
    public InstancedItem equippedAccessory;
    public List<InstancedItem> inventory;
    public List<InstancedMod> modInventory;
    public Dictionary<string, int> materials;
    public Dictionary<string, bool> unlockedAbilities;
}