using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Transform weaponPivot;

    [Header("Movement")]
    public float baseMoveSpeed = 5f;
    private float currentMoveSpeed;

    [Header("Class & Stats")]
    public string currentClassId = "warrior";
    public PlayerStats stats;
    public ClassDefinition classDef;

    [Header("Abilities")]
    public AbilitySystem abilitySystem;

    [Header("Equipment")]
    public InstancedItem equippedWeapon;
    public InstancedItem equippedArmor;
    public InstancedItem equippedAccessory;

    private Vector2 moveInput;
    private Vector2 aimInput;
    private Camera mainCam;
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction aimAction;
    private InputAction ability1Action;
    private InputAction ability2Action;
    private InputAction ability3Action;
    private InputAction interactAction;
    private InputAction dodgeAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        abilitySystem = GetComponent<AbilitySystem>();
        mainCam = Camera.main;

        playerInput = GetComponent<PlayerInput>();
        if (playerInput == null) playerInput = gameObject.AddComponent<PlayerInput>();

        moveAction = playerInput.actions["Move"];
        aimAction = playerInput.actions["Aim"];
        ability1Action = playerInput.actions["Ability1"];
        ability2Action = playerInput.actions["Ability2"];
        ability3Action = playerInput.actions["Ability3"];
        interactAction = playerInput.actions["Interact"];
        dodgeAction = playerInput.actions["Dodge"];

        LoadClass(currentClassId);
        RecalculateStats();
    }

    private void Update()
    {
        HandleInput();
        HandleWeaponAim();
        abilitySystem.UpdateCooldowns(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void HandleInput()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        if (moveInput.magnitude > 1) moveInput.Normalize();

        if (animator != null)
        {
            animator.SetFloat("MoveX", moveInput.x);
            animator.SetFloat("MoveY", moveInput.y);
            animator.SetBool("IsMoving", moveInput.magnitude > 0.1f);
        }

        if (ability1Action.WasPressedThisFrame()) abilitySystem.TryUseAbility(0);
        if (ability2Action.WasPressedThisFrame()) abilitySystem.TryUseAbility(1);
        if (ability3Action.WasPressedThisFrame()) abilitySystem.TryUseAbility(2);
    }

    private void Move()
    {
        rb.linearVelocity = moveInput * currentMoveSpeed;
    }

    private void HandleWeaponAim()
    {
        if (weaponPivot == null) return;

        Vector2 aimDir = GetAimDirection();
        float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        weaponPivot.rotation = Quaternion.Euler(0, 0, angle);

        if (aimDir.x < 0) spriteRenderer.flipX = true;
        else spriteRenderer.flipX = false;
    }

    public void LoadClass(string classId)
    {
        currentClassId = classId;
        classDef = DataLoader.GetClass(classId);
        if (classDef == null) return;

        stats = new PlayerStats(classDef.baseStats);
        abilitySystem.Initialize(classDef.activeAbilities, classDef.passiveAbilities);
        RecalculateStats();
    }

    public void RecalculateStats()
    {
        if (classDef == null) return;

        float totalDamage = classDef.baseStats.damage;
        float totalArmor = classDef.baseStats.armor;
        float totalHealth = classDef.baseStats.health;
        float totalCritChance = classDef.baseStats.critChance;
        float totalMoveSpeed = classDef.baseStats.moveSpeed;
        float totalAttackSpeed = 1f;
        float totalCritDamage = 1.5f;

        if (equippedWeapon != null)
        {
            var itemDef = DataLoader.GetItem(equippedWeapon.itemId);
            if (itemDef != null)
            {
                totalDamage += itemDef.baseDamage;
                totalAttackSpeed = itemDef.attackSpeed;
                totalCritChance += itemDef.critChance;
                totalCritDamage = itemDef.critDamage;
            }
            ApplyMods(equippedWeapon.socketedMods, ref totalDamage, ref totalArmor, ref totalHealth,
                ref totalCritChance, ref totalCritDamage, ref totalAttackSpeed, ref totalMoveSpeed);
        }

        if (equippedArmor != null)
        {
            var itemDef = DataLoader.GetItem(equippedArmor.itemId);
            if (itemDef != null)
            {
                totalArmor += itemDef.baseArmor;
                totalHealth += itemDef.healthBonus;
            }
            ApplyMods(equippedArmor.socketedMods, ref totalDamage, ref totalArmor, ref totalHealth,
                ref totalCritChance, ref totalCritDamage, ref totalAttackSpeed, ref totalMoveSpeed);
        }

        if (equippedAccessory != null)
        {
            ApplyMods(equippedAccessory.socketedMods, ref totalDamage, ref totalArmor, ref totalHealth,
                ref totalCritChance, ref totalCritDamage, ref totalAttackSpeed, ref totalMoveSpeed);
        }

        foreach (var passive in abilitySystem.activePassives)
        {
            ApplyPassiveEffect(passive, ref totalDamage, ref totalArmor, ref totalHealth,
                ref totalCritChance, ref totalCritDamage, ref totalAttackSpeed, ref totalMoveSpeed);
        }

        currentMoveSpeed = totalMoveSpeed;
        stats.SetCalculatedStats(totalHealth, totalArmor, totalDamage, totalCritChance, totalCritDamage, totalAttackSpeed, totalMoveSpeed);
    }

    private void ApplyMods(InstancedMod[] mods, ref float damage, ref float armor, ref float health,
        ref float critChance, ref float critDamage, ref float attackSpeed, ref float moveSpeed)
    {
        if (mods == null) return;
        foreach (var instancedMod in mods)
        {
            var modDef = DataLoader.GetMod(instancedMod.modId);
            if (modDef == null) continue;

            float magnitude = instancedMod.GetMagnitude(modDef);
            switch (modDef.effectType)
            {
                case "increase_damage": damage *= (1 + magnitude); break;
                case "increase_crit_chance": critChance += magnitude; break;
                case "increase_crit_damage": critDamage += magnitude; break;
                case "add_elemental_damage": damage *= (1 + magnitude); break;
                case "increase_max_health": health *= (1 + magnitude); break;
                case "increase_armor": armor *= (1 + magnitude); break;
                case "increase_dodge": break;
                case "lifesteal": break;
                case "increase_attack_speed": attackSpeed *= (1 + magnitude); break;
                case "increase_move_speed": moveSpeed *= (1 + magnitude); break;
                case "reduce_cooldown": break;
                case "increase_ability_strength": break;
                case "increase_status_chance": break;
            }
        }
    }

    private void ApplyPassiveEffect(AbilityDefinition passive, ref float damage, ref float armor, ref float health,
        ref float critChance, ref float critDamage, ref float attackSpeed, ref float moveSpeed)
    {
        switch (passive.id)
        {
            case "iron_skin": armor *= 1.2f; break;
            case "berserker": break;
            case "veteran": break;
            case "hawk_eye": break;
            case "critical_focus": critChance += 0.1f; critDamage += 0.5f; break;
            case "wind_walker": break;
            case "divine_favor": break;
            case "holy_aura": break;
            case "martyr": break;
            case "shadow_step": break;
            case "venom_mastery": break;
            case "opportunist": break;
        }
    }

    public void EquipWeapon(InstancedItem item)
    {
        equippedWeapon = item;
        RecalculateStats();
    }

    public void EquipArmor(InstancedItem item)
    {
        equippedArmor = item;
        RecalculateStats();
    }

    public void EquipAccessory(InstancedItem item)
    {
        equippedAccessory = item;
        RecalculateStats();
    }

    public void AddModToWeapon(string modId, int slotIndex)
    {
        if (equippedWeapon == null || equippedWeapon.socketedMods == null) return;
        if (slotIndex < 0 || slotIndex >= equippedWeapon.socketedMods.Length) return;

        var modDef = DataLoader.GetMod(modId);
        var itemDef = DataLoader.GetItem(equippedWeapon.itemId);
        if (modDef == null || itemDef == null) return;

        if (slotIndex < itemDef.polaritySlots.Length && itemDef.polaritySlots[slotIndex] != modDef.polarity)
        {
            Debug.Log("Polarity mismatch!");
            return;
        }

        equippedWeapon.socketedMods[slotIndex] = new InstancedMod { modId = modId, currentRank = 0 };
        RecalculateStats();
    }

    public void UpgradeMod(InstancedItem item, int slotIndex)
    {
        if (item == null || item.socketedMods == null || slotIndex >= item.socketedMods.Length) return;
        var instancedMod = item.socketedMods[slotIndex];
        if (instancedMod == null) return;

        var modDef = DataLoader.GetMod(instancedMod.modId);
        if (modDef == null || instancedMod.currentRank >= modDef.maxRank) return;

        instancedMod.currentRank++;
        RecalculateStats();
    }

    public void TakeDamage(float damage)
    {
        float mitigated = damage * (100f / (100f + stats.armor));
        stats.currentHealth -= mitigated;
        if (stats.currentHealth <= 0) Die();
    }

    public void Heal(float amount)
    {
        stats.currentHealth = Mathf.Min(stats.currentHealth + amount, stats.maxHealth);
    }

    private void Die()
    {
        Debug.Log("Player died");
        SaveSystem.Instance?.SaveGame();
        UnityEngine.SceneManagement.SceneManager.LoadScene("HubScene");
    }

    public Vector2 GetAimDirection()
    {
        if (mainCam == null) return Vector2.right;

        if (aimAction != null)
        {
            Vector2 screenPos = aimAction.ReadValue<Vector2>();
            Vector3 worldPos = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
            return (worldPos - transform.position).normalized;
        }

        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        return (mousePos - transform.position).normalized;
    }

    private void OnEnable()
    {
        if (playerInput != null) playerInput.Enable();
    }

    private void OnDisable()
    {
        if (playerInput != null) playerInput.Disable();
    }
}

[System.Serializable]
public class PlayerStats
{
    public float maxHealth;
    public float currentHealth;
    public float armor;
    public float damage;
    public float critChance;
    public float critDamage;
    public float attackSpeed;
    public float moveSpeed;

    public PlayerStats(BaseStats baseStats)
    {
        maxHealth = baseStats.health;
        currentHealth = baseStats.health;
        armor = baseStats.armor;
        damage = baseStats.damage;
        critChance = baseStats.critChance;
        critDamage = 1.5f;
        attackSpeed = 1f;
        moveSpeed = baseStats.moveSpeed;
    }

    public void SetCalculatedStats(float health, float armor, float damage, float critChance, float critDamage, float attackSpeed, float moveSpeed)
    {
        float healthPct = maxHealth > 0 ? currentHealth / maxHealth : 1f;
        maxHealth = health;
        currentHealth = health * healthPct;
        this.armor = armor;
        this.damage = damage;
        this.critChance = critChance;
        this.critDamage = critDamage;
        this.attackSpeed = attackSpeed;
        this.moveSpeed = moveSpeed;
    }
}