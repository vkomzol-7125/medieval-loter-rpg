using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    public int maxInventorySize = 50;
    public List<InstancedItem> items = new List<InstancedItem>();
    public List<InstancedMod> mods = new List<InstancedMod>();
    public int credits = 0;
    public Dictionary<string, int> materials = new Dictionary<string, int>();

    public bool AddItem(InstancedItem item)
    {
        if (items.Count >= maxInventorySize)
        {
            Debug.Log("Inventory full!");
            return false;
        }
        items.Add(item);
        return true;
    }

    public void RemoveItem(InstancedItem item)
    {
        items.Remove(item);
    }

    public bool AddMod(InstancedMod mod)
    {
        mods.Add(mod);
        return true;
    }

    public void RemoveMod(InstancedMod mod)
    {
        mods.Remove(mod);
    }

    public void AddCredits(int amount)
    {
        credits += amount;
    }

    public bool SpendCredits(int amount)
    {
        if (credits >= amount)
        {
            credits -= amount;
            return true;
        }
        return false;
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

    public InstancedItem GetItem(int index)
    {
        if (index >= 0 && index < items.Count)
            return items[index];
        return null;
    }

    public InstancedMod GetMod(int index)
    {
        if (index >= 0 && index < mods.Count)
            return mods[index];
        return null;
    }

    public List<InstancedItem> GetItemsByType(string type)
    {
        List<InstancedItem> result = new List<InstancedItem>();
        foreach (var item in items)
        {
            var def = DataLoader.GetItem(item.itemId);
            if (def != null && def.type == type)
                result.Add(item);
        }
        return result;
    }

    public List<InstancedMod> GetModsBySocketType(string socketType)
    {
        List<InstancedMod> result = new List<InstancedMod>();
        foreach (var mod in mods)
        {
            var def = DataLoader.GetMod(mod.modId);
            if (def != null && def.socketType == socketType)
                result.Add(mod);
        }
        return result;
    }
}