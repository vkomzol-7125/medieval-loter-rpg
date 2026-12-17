using System.Collections.Generic;
using UnityEngine;

public static class DataLoader
{
    private static ClassDatabase _classDB;
    private static ModDatabase _modDB;
    private static ItemDatabase _itemDB;

    public static ClassDatabase ClassDB
    {
        get
        {
            if (_classDB == null) LoadClassDatabase();
            return _classDB;
        }
    }

    public static ModDatabase ModDB
    {
        get
        {
            if (_modDB == null) LoadModDatabase();
            return _modDB;
        }
    }

    public static ItemDatabase ItemDB
    {
        get
        {
            if (_itemDB == null) LoadItemDatabase();
            return _itemDB;
        }
    }

    private static void LoadClassDatabase()
    {
        TextAsset json = Resources.Load<TextAsset>("Classes/class_definitions");
        if (json != null)
        {
            _classDB = JsonUtility.FromJson<ClassDatabase>(json.text);
        }
        else
        {
            Debug.LogError("Class definitions not found in Resources/Classes/class_definitions.json");
            _classDB = new ClassDatabase { classes = new ClassDefinition[0] };
        }
    }

    private static void LoadModDatabase()
    {
        TextAsset json = Resources.Load<TextAsset>("Mods/mod_definitions");
        if (json != null)
        {
            _modDB = JsonUtility.FromJson<ModDatabase>(json.text);
        }
        else
        {
            Debug.LogError("Mod definitions not found in Resources/Mods/mod_definitions.json");
            _modDB = new ModDatabase { mods = new ModDefinition[0] };
        }
    }

    private static void LoadItemDatabase()
    {
        TextAsset json = Resources.Load<TextAsset>("Items/item_definitions");
        if (json != null)
        {
            _itemDB = JsonUtility.FromJson<ItemDatabase>(json.text);
        }
        else
        {
            Debug.LogError("Item definitions not found in Resources/Items/item_definitions.json");
            _itemDB = new ItemDatabase { items = new ItemDefinition[0] };
        }
    }

    public static ClassDefinition GetClass(string id)
    {
        foreach (var c in ClassDB.classes)
            if (c.id == id) return c;
        return null;
    }

    public static ModDefinition GetMod(string id)
    {
        foreach (var m in ModDB.mods)
            if (m.id == id) return m;
        return null;
    }

    public static ItemDefinition GetItem(string id)
    {
        foreach (var i in ItemDB.items)
            if (i.id == id) return i;
        return null;
    }

    public static ItemDefinition GetRandomItem(string type = "", string rarity = "", int minLevel = 1, int maxLevel = 30)
    {
        List<ItemDefinition> candidates = new List<ItemDefinition>();
        foreach (var item in ItemDB.items)
        {
            if (!string.IsNullOrEmpty(type) && item.type != type) continue;
            if (!string.IsNullOrEmpty(rarity) && item.rarity != rarity) continue;
            if (item.levelRequirement < minLevel || item.levelRequirement > maxLevel) continue;
            candidates.Add(item);
        }
        if (candidates.Count == 0) return null;
        return candidates[Random.Range(0, candidates.Count)];
    }

    public static ModDefinition GetRandomMod(string socketType = "", string polarity = "", string rarity = "")
    {
        List<ModDefinition> candidates = new List<ModDefinition>();
        foreach (var mod in ModDB.mods)
        {
            if (!string.IsNullOrEmpty(socketType) && mod.socketType != socketType) continue;
            if (!string.IsNullOrEmpty(polarity) && mod.polarity != polarity) continue;
            if (!string.IsNullOrEmpty(rarity) && mod.rarity != rarity) continue;
            candidates.Add(mod);
        }
        if (candidates.Count == 0) return null;
        return candidates[Random.Range(0, candidates.Count)];
    }
}