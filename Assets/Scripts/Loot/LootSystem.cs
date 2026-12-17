using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class LootSystem
{
    private static System.Random rng = new System.Random();

    public static InstancedItem GenerateInstancedItem(string itemId, int playerLevel = 1)
    {
        var itemDef = DataLoader.GetItem(itemId);
        if (itemDef == null) return null;

        var instanced = new InstancedItem
        {
            itemId = itemId,
            currentLevel = Mathf.Max(1, itemDef.levelRequirement),
            socketedMods = new InstancedMod[itemDef.modSlots],
            experience = 0
        };

        int modsToAdd = Random.Range(0, itemDef.modSlots + 1);
        List<int> availableSlots = Enumerable.Range(0, itemDef.modSlots).ToList();

        for (int i = 0; i < modsToAdd && availableSlots.Count > 0; i++)
        {
            int slotIndex = availableSlots[rng.Next(availableSlots.Count)];
            availableSlots.Remove(slotIndex);

            string polarity = itemDef.polaritySlots[slotIndex];
            var mod = DataLoader.GetRandomMod(itemDef.type, polarity);
            if (mod != null)
            {
                instanced.socketedMods[slotIndex] = new InstancedMod
                {
                    modId = mod.id,
                    currentRank = Random.Range(0, mod.maxRank),
                    currentMagnitude = mod.baseMagnitude + (Random.Range(0, mod.maxRank) * mod.magnitudePerRank)
                };
            }
        }

        return instanced;
    }

    public static InstancedItem GenerateRandomItem(string type = "", string rarity = "", int minLevel = 1, int maxLevel = 30)
    {
        var itemDef = DataLoader.GetRandomItem(type, rarity, minLevel, maxLevel);
        if (itemDef == null) return null;
        return GenerateInstancedItem(itemDef.id);
    }

    public static InstancedMod GenerateRandomMod(string socketType = "", string polarity = "", string rarity = "")
    {
        var modDef = DataLoader.GetRandomMod(socketType, polarity, rarity);
        if (modDef == null) return null;

        return new InstancedMod
        {
            modId = modDef.id,
            currentRank = Random.Range(0, modDef.maxRank + 1)
        };
    }

    public static void UpgradeMod(InstancedMod mod)
    {
        var modDef = DataLoader.GetMod(mod.modId);
        if (modDef == null || mod.currentRank >= modDef.maxRank) return;
        mod.currentRank++;
    }

    public static bool CanUpgradeMod(InstancedMod mod, PlayerInventory inventory)
    {
        var modDef = DataLoader.GetMod(mod.modId);
        if (modDef == null || mod.currentRank >= modDef.maxRank) return false;

        if (inventory.credits < modDef.upgradeCost.credits) return false;

        foreach (var mat in modDef.upgradeCost.materials)
        {
            if (!inventory.materials.ContainsKey(mat.Key) || inventory.materials[mat.Key] < mat.Value)
                return false;
        }
        return true;
    }

    public static void ApplyUpgradeCost(InstancedMod mod, PlayerInventory inventory)
    {
        var modDef = DataLoader.GetMod(mod.modId);
        if (modDef == null) return;

        inventory.credits -= modDef.upgradeCost.credits;
        foreach (var mat in modDef.upgradeCost.materials)
        {
            inventory.materials[mat.Key] -= mat.Value;
        }
    }

    public static float CalculateItemPower(InstancedItem item)
    {
        var itemDef = DataLoader.GetItem(item.itemId);
        if (itemDef == null) return 0;

        float power = 0;
        power += itemDef.baseDamage * 2f;
        power += itemDef.baseArmor * 1.5f;
        power += itemDef.healthBonus * 0.5f;
        power += itemDef.critChance * 100f;
        power += (itemDef.critDamage - 1f) * 50f;

        if (item.socketedMods != null)
        {
            foreach (var mod in item.socketedMods)
            {
                if (mod == null) continue;
                var modDef = DataLoader.GetMod(mod.modId);
                if (modDef == null) continue;
                power += mod.GetMagnitude(modDef) * 100f * (mod.currentRank + 1);
            }
        }

        return power;
    }

    public static InstancedItem FuseItems(InstancedItem baseItem, InstancedItem fuseItem)
    {
        var baseDef = DataLoader.GetItem(baseItem.itemId);
        var fuseDef = DataLoader.GetItem(fuseItem.itemId);
        if (baseDef == null || fuseDef == null || baseDef.id != fuseDef.id) return baseItem;

        baseItem.currentLevel = Mathf.Min(baseItem.currentLevel + 1, 30);
        baseItem.experience += fuseItem.experience + 100;

        if (baseItem.socketedMods != null && fuseItem.socketedMods != null)
        {
            for (int i = 0; i < baseItem.socketedMods.Length; i++)
            {
                if (baseItem.socketedMods[i] == null && fuseItem.socketedMods[i] != null)
                {
                    baseItem.socketedMods[i] = fuseItem.socketedMods[i];
                }
                else if (baseItem.socketedMods[i] != null && fuseItem.socketedMods[i] != null &&
                         baseItem.socketedMods[i].modId == fuseItem.socketedMods[i].modId)
                {
                    baseItem.socketedMods[i].currentRank = Mathf.Min(
                        baseItem.socketedMods[i].currentRank + 1,
                        DataLoader.GetMod(baseItem.socketedMods[i].modId)?.maxRank ?? 5
                    );
                }
            }
        }

        return baseItem;
    }
}