using UnityEngine;
using UnityEditor;
using System.IO;

public class CreatePlaceholderArt
{
    [MenuItem("Tools/Create Placeholder Art")]
    public static void CreateAll()
    {
        string artPath = "Assets/Art/Placeholders";
        if (!Directory.Exists(artPath)) Directory.CreateDirectory(artPath);

        CreateSprite(artPath, "player", Color.blue, 32, 32);
        CreateSprite(artPath, "goblin", Color.red, 32, 32);
        CreateSprite(artPath, "orc", new Color(0.5f, 0.3f, 0.1f), 40, 40);
        CreateSprite(artPath, "skeleton", Color.white, 32, 32);
        CreateSprite(artPath, "bandit", new Color(0.3f, 0.2f, 0.1f), 32, 32);
        CreateSprite(artPath, "wolf", Color.gray, 32, 24);
        CreateSprite(artPath, "troll", new Color(0.2f, 0.5f, 0.2f), 48, 48);
        CreateSprite(artPath, "necromancer", new Color(0.3f, 0f, 0.3f), 32, 32);
        CreateSprite(artPath, "drake", new Color(0.6f, 0.2f, 0.1f), 48, 32);
        CreateSprite(artPath, "golem", new Color(0.4f, 0.4f, 0.4f), 48, 48);
        CreateSprite(artPath, "spider", new Color(0.2f, 0.1f, 0.1f), 32, 32);
        CreateSprite(artPath, "spirit", new Color(0.5f, 0.5f, 1f), 32, 32);
        CreateSprite(artPath, "boss_dragon", new Color(0.8f, 0.1f, 0.1f), 64, 64);

        CreateSprite(artPath, "room_floor", new Color(0.3f, 0.3f, 0.3f), 32, 32);
        CreateSprite(artPath, "room_wall", new Color(0.2f, 0.2f, 0.2f), 32, 32);
        CreateSprite(artPath, "corridor_floor", new Color(0.25f, 0.25f, 0.25f), 32, 32);
        CreateSprite(artPath, "corridor_wall", new Color(0.15f, 0.15f, 0.15f), 32, 32);

        CreateSprite(artPath, "biome_forest", new Color(0.1f, 0.4f, 0.1f), 64, 64);
        CreateSprite(artPath, "biome_desert", new Color(0.8f, 0.7f, 0.3f), 64, 64);
        CreateSprite(artPath, "biome_swamp", new Color(0.2f, 0.4f, 0.2f), 64, 64);
        CreateSprite(artPath, "biome_mountain", new Color(0.4f, 0.4f, 0.5f), 64, 64);
        CreateSprite(artPath, "biome_ruins", new Color(0.3f, 0.25f, 0.2f), 64, 64);

        CreateSprite(artPath, "projectile_arrow", Color.yellow, 16, 4);
        CreateSprite(artPath, "projectile_fireball", new Color(1f, 0.4f, 0f), 16, 16);
        CreateSprite(artPath, "projectile_magic", new Color(0.4f, 0.4f, 1f), 12, 12);
        CreateSprite(artPath, "projectile_poison", new Color(0.2f, 0.8f, 0.2f), 12, 12);
        CreateSprite(artPath, "projectile_ice", new Color(0.5f, 0.8f, 1f), 12, 12);
        CreateSprite(artPath, "projectile_lightning", new Color(1f, 1f, 0.2f), 12, 12);

        CreateSprite(artPath, "chest_closed", new Color(0.5f, 0.3f, 0.1f), 32, 32);
        CreateSprite(artPath, "chest_open", new Color(0.7f, 0.5f, 0.2f), 32, 32);

        CreateSprite(artPath, "ui_background", new Color(0.1f, 0.1f, 0.15f, 0.9f), 100, 100);
        CreateSprite(artPath, "ui_panel", new Color(0.15f, 0.15f, 0.2f, 0.95f), 100, 100);
        CreateSprite(artPath, "ui_button", new Color(0.2f, 0.3f, 0.4f, 1f), 100, 40);
        CreateSprite(artPath, "ui_button_hover", new Color(0.3f, 0.4f, 0.5f, 1f), 100, 40);
        CreateSprite(artPath, "ui_slot", new Color(0.25f, 0.25f, 0.3f, 1f), 64, 64);
        CreateSprite(artPath, "ui_slot_hover", new Color(0.35f, 0.35f, 0.4f, 1f), 64, 64);

        CreateSprite(artPath, "mod_damage", new Color(1f, 0.3f, 0.3f), 48, 48);
        CreateSprite(artPath, "mod_crit", new Color(1f, 1f, 0.3f), 48, 48);
        CreateSprite(artPath, "mod_elemental", new Color(0.3f, 0.3f, 1f), 48, 48);
        CreateSprite(artPath, "mod_defense", new Color(0.3f, 1f, 0.3f), 48, 48);
        CreateSprite(artPath, "mod_utility", new Color(0.7f, 0.3f, 1f), 48, 48);

        CreateSprite(artPath, "weapon_iron_sword", new Color(0.7f, 0.7f, 0.8f), 48, 16);
        CreateSprite(artPath, "weapon_steel_sword", new Color(0.8f, 0.8f, 0.9f), 48, 16);
        CreateSprite(artPath, "weapon_iron_bow", new Color(0.5f, 0.3f, 0.2f), 48, 24);
        CreateSprite(artPath, "weapon_staff", new Color(0.4f, 0.3f, 0.5f), 48, 16);
        CreateSprite(artPath, "weapon_dagger", new Color(0.6f, 0.6f, 0.7f), 32, 12);
        CreateSprite(artPath, "weapon_greatsword", new Color(0.6f, 0.6f, 0.7f), 64, 20);
        CreateSprite(artPath, "weapon_crossbow", new Color(0.4f, 0.3f, 0.2f), 40, 28);
        CreateSprite(artPath, "weapon_hammer", new Color(0.5f, 0.5f, 0.5f), 40, 24);
        CreateSprite(artPath, "weapon_wand", new Color(0.5f, 0.4f, 0.6f), 40, 12);
        CreateSprite(artPath, "armor_leather", new Color(0.4f, 0.3f, 0.2f), 32, 32);
        CreateSprite(artPath, "armor_chain", new Color(0.6f, 0.6f, 0.65f), 32, 32);
        CreateSprite(artPath, "armor_plate", new Color(0.7f, 0.7f, 0.75f), 32, 32);
        CreateSprite(artPath, "armor_robe", new Color(0.3f, 0.2f, 0.4f), 32, 32);
        CreateSprite(artPath, "armor_cloth", new Color(0.5f, 0.4f, 0.5f), 32, 32);
        CreateSprite(artPath, "accessory_ring", new Color(1f, 0.85f, 0.3f), 24, 24);
        CreateSprite(artPath, "accessory_amulet", new Color(0.8f, 0.6f, 1f), 24, 24);
        CreateSprite(artPath, "accessory_belt", new Color(0.3f, 0.2f, 0.1f), 32, 16);
        CreateSprite(artPath, "accessory_boots", new Color(0.3f, 0.2f, 0.1f), 28, 24);
        CreateSprite(artPath, "accessory_gloves", new Color(0.4f, 0.3f, 0.2f), 24, 20);
        CreateSprite(artPath, "accessory_cloak", new Color(0.2f, 0.2f, 0.3f), 32, 32);

        AssetDatabase.Refresh();
        Debug.Log("Placeholder art created!");
    }

    static void CreateSprite(string folder, string name, Color color, int width, int height)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[width * height];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        tex.filterMode = FilterMode.Point;

        byte[] bytes = tex.EncodeToPNG();
        string path = Path.Combine(folder, name + ".png");
        File.WriteAllBytes(path, bytes);
        Object.DestroyImmediate(tex);
    }
}