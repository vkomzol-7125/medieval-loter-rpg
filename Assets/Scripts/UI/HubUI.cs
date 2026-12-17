using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class HubUI : MonoBehaviour
{
    public static HubUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    [Header("Panels")]
    public GameObject missionPanel;
    public GameObject inventoryPanel;
    public GameObject characterPanel;
    public GameObject modPanel;
    public GameObject missionDetailPanel;

    [Header("Mission List")]
    public Transform missionListContainer;
    public GameObject missionButtonPrefab;

    [Header("Mission Detail")]
    public TextMeshProUGUI missionNameText;
    public TextMeshProUGUI missionLevelText;
    public TextMeshProUGUI missionTypeText;
    public TextMeshProUGUI missionBiomeText;
    public TextMeshProUGUI missionDescriptionText;
    public Button startMissionButton;

    [Header("Inventory")]
    public Transform inventoryGrid;
    public GameObject inventorySlotPrefab;
    public TextMeshProUGUI creditsText;
    public TextMeshProUGUI materialsText;

    [Header("Character")]
    public TextMeshProUGUI charNameText;
    public TextMeshProUGUI charLevelText;
    public TextMeshProUGUI charXPText;
    public Slider xpSlider;
    public TextMeshProUGUI skillPointsText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI armorText;
    public TextMeshProUGUI damageText;
    public TextMeshProUGUI critChanceText;
    public TextMeshProUGUI critDamageText;
    public TextMeshProUGUI attackSpeedText;
    public TextMeshProUGUI moveSpeedText;
    public Transform abilityListContainer;
    public GameObject abilitySlotPrefab;

    [Header("Mod Screen")]
    public Transform weaponModSlots;
    public Transform armorModSlots;
    public Transform accessoryModSlots;
    public Transform availableModsList;
    public GameObject modSlotPrefab;
    public GameObject availableModPrefab;
    public TextMeshProUGUI selectedModInfo;

    private PlayerController player;
    private MissionData selectedMission;
    private InstancedItem selectedItem;
    private InstancedMod selectedMod;
    private int selectedSlotIndex = -1;
    private string selectedSlotType = "";

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        if (player == null) return;

        ShowPanel("Mission");
        RefreshMissionList();
        RefreshInventory();
        RefreshCharacter();
        RefreshModScreen();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInventory();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            ToggleCharacter();
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            ToggleModScreen();
        }
    }

    public void ShowPanel(string panelName)
    {
        missionPanel.SetActive(panelName == "Mission");
        inventoryPanel.SetActive(panelName == "Inventory");
        characterPanel.SetActive(panelName == "Character");
        modPanel.SetActive(panelName == "Mods");
    }

    public void OnMissionTabClick() => ShowPanel("Mission");
    public void OnInventoryTabClick() => ShowPanel("Inventory");
    public void OnCharacterTabClick() => ShowPanel("Character");
    public void OnModsTabClick() => ShowPanel("Mods");

    private void RefreshMissionList()
    {
        foreach (Transform child in missionListContainer) Destroy(child.gameObject);

        var missions = MissionManager.Instance.GetAvailableMissions(player.GetComponent<PlayerProgression>().level);
        foreach (var mission in missions)
        {
            GameObject btn = Instantiate(missionButtonPrefab, missionListContainer);
            var text = btn.GetComponentInChildren<TextMeshProUGUI>();
            text.text = $"{mission.displayName} (Lvl {mission.recommendedLevel})";

            var button = btn.GetComponent<Button>();
            var m = mission;
            button.onClick.AddListener(() => SelectMission(m));
        }
    }

    private void SelectMission(MissionData mission)
    {
        selectedMission = mission;
        missionDetailPanel.SetActive(true);

        missionNameText.text = mission.displayName;
        missionLevelText.text = $"Recommended Level: {mission.recommendedLevel}";
        missionTypeText.text = $"Type: {mission.type}";
        missionBiomeText.text = $"Biome: {mission.biome}";
        missionDescriptionText.text = GetMissionDescription(mission);

        startMissionButton.onClick.RemoveAllListeners();
        startMissionButton.onClick.AddListener(() => StartSelectedMission());
        startMissionButton.interactable = true;
    }

    private string GetMissionDescription(MissionData mission)
    {
        string desc = "";
        if (mission.type == MissionType.Dungeon)
            desc = $"A {mission.biome} dungeon with {mission.minRooms}-{mission.maxRooms} rooms.";
        else
            desc = $"An open {mission.biome} area with random encounters.";
        desc += "\n\nPossible Enemies: " + string.Join(", ", mission.enemyTypes);
        return desc;
    }

    private void StartSelectedMission()
    {
        if (selectedMission != null)
        {
            MissionManager.Instance.StartMission(selectedMission.missionId);
        }
    }

    public void ToggleInventory()
    {
        bool active = !inventoryPanel.activeSelf;
        if (active) RefreshInventory();
        ShowPanel(active ? "Inventory" : "Mission");
    }

    public void ToggleCharacter()
    {
        bool active = !characterPanel.activeSelf;
        if (active) RefreshCharacter();
        ShowPanel(active ? "Character" : "Mission");
    }

    public void ToggleModScreen()
    {
        bool active = !modPanel.activeSelf;
        if (active) RefreshModScreen();
        ShowPanel(active ? "Mods" : "Mission");
    }

    private void RefreshInventory()
    {
        foreach (Transform child in inventoryGrid) Destroy(child.gameObject);

        var inventory = player.GetComponent<PlayerInventory>();
        creditsText.text = $"Credits: {inventory.credits}";

        string matText = "Materials:\n";
        foreach (var mat in inventory.materials)
            matText += $"{mat.Key}: {mat.Value}\n";
        materialsText.text = matText;

        foreach (var item in inventory.items)
        {
            GameObject slot = Instantiate(inventorySlotPrefab, inventoryGrid);
            var itemDef = DataLoader.GetItem(item.itemId);
            if (itemDef != null)
            {
                var text = slot.GetComponentInChildren<TextMeshProUGUI>();
                text.text = $"{itemDef.name}\nLvl {item.currentLevel}";
                var btn = slot.GetComponent<Button>();
                var i = item;
                btn.onClick.AddListener(() => SelectItemForModding(i));
            }
        }
    }

    private void SelectItemForModding(InstancedItem item)
    {
        selectedItem = item;
        selectedSlotIndex = -1;
        selectedSlotType = "";
        ShowPanel("Mods");
        RefreshModScreen();
    }

    private void RefreshCharacter()
    {
        var progression = player.GetComponent<PlayerProgression>();
        var classDef = DataLoader.GetClass(player.currentClassId);

        charNameText.text = classDef?.displayName ?? "Unknown";
        charLevelText.text = $"Level {progression.level}";
        charXPText.text = $"XP: {progression.experience} / {GetXPForNextLevel(progression.level)}";
        xpSlider.maxValue = GetXPForNextLevel(progression.level);
        xpSlider.value = progression.experience;
        skillPointsText.text = $"Skill Points: {progression.skillPoints}";

        healthText.text = $"Health: {Mathf.RoundToInt(player.stats.maxHealth)}";
        armorText.text = $"Armor: {Mathf.RoundToInt(player.stats.armor)}";
        damageText.text = $"Damage: {Mathf.RoundToInt(player.stats.damage)}";
        critChanceText.text = $"Crit Chance: {(player.stats.critChance * 100f):F1}%";
        critDamageText.text = $"Crit Damage: {(player.stats.critDamage * 100f):F0}%";
        attackSpeedText.text = $"Attack Speed: {player.stats.attackSpeed:F2}";
        moveSpeedText.text = $"Move Speed: {player.stats.moveSpeed:F1}";

        foreach (Transform child in abilityListContainer) Destroy(child.gameObject);

        if (classDef != null)
        {
            foreach (var ability in classDef.activeAbilities)
            {
                GameObject slot = Instantiate(abilitySlotPrefab, abilityListContainer);
                var text = slot.GetComponentInChildren<TextMeshProUGUI>();
                bool unlocked = progression.unlockedAbilities.ContainsKey(ability.id) && progression.unlockedAbilities[ability.id];
                text.text = $"{ability.name} (CD: {ability.cooldown}s) {(unlocked ? "" : "- LOCKED")}";
            }
            foreach (var ability in classDef.passiveAbilities)
            {
                GameObject slot = Instantiate(abilitySlotPrefab, abilityListContainer);
                var text = slot.GetComponentInChildren<TextMeshProUGUI>();
                bool unlocked = progression.unlockedAbilities.ContainsKey(ability.id) && progression.unlockedAbilities[ability.id];
                text.text = $"[Passive] {ability.name} {(unlocked ? "" : "- LOCKED")}";
            }
        }
    }

    private int GetXPForNextLevel(int level)
    {
        return 100 + (level - 1) * 50 + (level - 1) * (level - 1) * 10;
    }

    private void RefreshModScreen()
    {
        foreach (Transform child in weaponModSlots) Destroy(child.gameObject);
        foreach (Transform child in armorModSlots) Destroy(child.gameObject);
        foreach (Transform child in accessoryModSlots) Destroy(child.gameObject);
        foreach (Transform child in availableModsList) Destroy(child.gameObject);

        if (selectedItem == null)
        {
            selectedModInfo.text = "Select an item from Inventory to modify";
            return;
        }

        var itemDef = DataLoader.GetItem(selectedItem.itemId);
        if (itemDef == null) return;

        selectedModInfo.text = $"{itemDef.name} (Lvl {selectedItem.currentLevel})\nSlots: {itemDef.modSlots}";

        Transform targetContainer = null;
        switch (itemDef.type)
        {
            case "Weapon": targetContainer = weaponModSlots; break;
            case "Armor": targetContainer = armorModSlots; break;
            case "Accessory": targetContainer = accessoryModSlots; break;
        }

        if (targetContainer != null && itemDef.polaritySlots != null)
        {
            for (int i = 0; i < itemDef.modSlots; i++)
            {
                GameObject slot = Instantiate(modSlotPrefab, targetContainer);
                var text = slot.GetComponentInChildren<TextMeshProUGUI>();
                string polarity = i < itemDef.polaritySlots.Length ? itemDef.polaritySlots[i] : "Any";

                InstancedMod mod = (selectedItem.socketedMods != null && i < selectedItem.socketedMods.Length)
                    ? selectedItem.socketedMods[i] : null;

                if (mod != null)
                {
                    var modDef = DataLoader.GetMod(mod.modId);
                    text.text = $"{modDef?.name ?? "Unknown"} (Rank {mod.currentRank})\n[{polarity}]";
                }
                else
                {
                    text.text = $"Empty [{polarity}]";
                }

                var btn = slot.GetComponent<Button>();
                int index = i;
                btn.onClick.AddListener(() => SelectModSlot(index, polarity, itemDef.type));
            }
        }

        var inventory = player.GetComponent<PlayerInventory>();
        var availableMods = inventory.GetModsBySocketType(itemDef.type);
        foreach (var mod in availableMods)
        {
            GameObject modObj = Instantiate(availableModPrefab, availableModsList);
            var modDef = DataLoader.GetMod(mod.modId);
            var text = modObj.GetComponentInChildren<TextMeshProUGUI>();
            text.text = $"{modDef?.name ?? "Unknown"} (Rank {mod.currentRank})";
            var btn = modObj.GetComponent<Button>();
            var m = mod;
            btn.onClick.AddListener(() => ApplyModToSlot(m));
        }
    }

    private void SelectModSlot(int index, string polarity, string slotType)
    {
        selectedSlotIndex = index;
        selectedSlotType = slotType;
        var itemDef = DataLoader.GetItem(selectedItem.itemId);
        InstancedMod mod = (selectedItem.socketedMods != null && index < selectedItem.socketedMods.Length)
            ? selectedItem.socketedMods[index] : null;

        if (mod != null)
        {
            var modDef = DataLoader.GetMod(mod.modId);
            selectedModInfo.text = $"{modDef.name} (Rank {mod.currentRank}/{modDef.maxRank})\nEffect: {modDef.description}\nMagnitude: {mod.GetMagnitude(modDef):P0}";
        }
        else
        {
            selectedModInfo.text = $"Empty slot [{polarity}]\nSelect a mod from the list to insert";
        }
    }

    private void ApplyModToSlot(InstancedMod mod)
    {
        if (selectedItem == null || selectedSlotIndex < 0) return;

        var modDef = DataLoader.GetMod(mod.modId);
        var itemDef = DataLoader.GetItem(selectedItem.itemId);
        if (modDef == null || itemDef == null) return;

        if (selectedSlotIndex < itemDef.polaritySlots.Length &&
            itemDef.polaritySlots[selectedSlotIndex] != modDef.polarity)
        {
            selectedModInfo.text = "Polarity mismatch!";
            return;
        }

        if (selectedItem.socketedMods == null)
            selectedItem.socketedMods = new InstancedMod[itemDef.modSlots];

        selectedItem.socketedMods[selectedSlotIndex] = new InstancedMod
        {
            modId = mod.modId,
            currentRank = mod.currentRank
        };

        player.GetComponent<PlayerInventory>().mods.Remove(mod);
        player.RecalculateStats();
        RefreshModScreen();
        RefreshInventory();
    }

    public void OnUpgradeModClick()
    {
        if (selectedItem == null || selectedSlotIndex < 0) return;

        var mod = selectedItem.socketedMods[selectedSlotIndex];
        if (mod == null) return;

        var modDef = DataLoader.GetMod(mod.modId);
        if (modDef == null || mod.currentRank >= modDef.maxRank) return;

        var inventory = player.GetComponent<PlayerInventory>();
        if (!LootSystem.CanUpgradeMod(mod, inventory)) return;

        LootSystem.ApplyUpgradeCost(mod, inventory);
        LootSystem.UpgradeMod(mod);
        player.RecalculateStats();
        RefreshModScreen();
    }

    public void OnRemoveModClick()
    {
        if (selectedItem == null || selectedSlotIndex < 0) return;

        var mod = selectedItem.socketedMods[selectedSlotIndex];
        if (mod == null) return;

        player.GetComponent<PlayerInventory>().mods.Add(mod);
        selectedItem.socketedMods[selectedSlotIndex] = null;
        player.RecalculateStats();
        RefreshModScreen();
    }
}