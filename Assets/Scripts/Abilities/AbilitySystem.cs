using UnityEngine;
using System.Collections.Generic;

public class AbilitySystem : MonoBehaviour
{
    [Header("Active Abilities")]
    public ActiveAbility[] activeAbilities = new ActiveAbility[3];
    public float[] cooldownTimers = new float[3];

    [Header("Passive Abilities")]
    public List<AbilityDefinition> activePassives = new List<AbilityDefinition>();

    private PlayerController player;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    public void Initialize(AbilityDefinition[] activeDefs, AbilityDefinition[] passiveDefs)
    {
        for (int i = 0; i < 3; i++)
        {
            if (i < activeDefs.Length && activeDefs[i] != null)
            {
                activeAbilities[i] = CreateAbility(activeDefs[i]);
                cooldownTimers[i] = 0f;
            }
            else
            {
                activeAbilities[i] = null;
                cooldownTimers[i] = 0f;
            }
        }

        activePassives.Clear();
        if (passiveDefs != null)
        {
            foreach (var p in passiveDefs)
                if (p != null) activePassives.Add(p);
        }
    }

    private ActiveAbility CreateAbility(AbilityDefinition def)
    {
        switch (def.id)
        {
            case "shield_bash": return new ShieldBashAbility(def);
            case "whirlwind": return new WhirlwindAbility(def);
            case "charge": return new ChargeAbility(def);
            case "multishot": return new MultishotAbility(def);
            case "explosive_arrow": return new ExplosiveArrowAbility(def);
            case "evasive_roll": return new EvasiveRollAbility(def);
            case "heal": return new HealAbility(def);
            case "smite": return new SmiteAbility(def);
            case "blessing": return new BlessingAbility(def);
            case "backstab": return new BackstabAbility(def);
            case "smoke_bomb": return new SmokeBombAbility(def);
            case "poison_blade": return new PoisonBladeAbility(def);
            default: return new GenericAbility(def);
        }
    }

    public void UpdateCooldowns(float deltaTime)
    {
        for (int i = 0; i < 3; i++)
        {
            if (cooldownTimers[i] > 0)
                cooldownTimers[i] -= deltaTime;
        }
    }

    public bool TryUseAbility(int slot)
    {
        if (slot < 0 || slot >= 3) return false;
        if (activeAbilities[slot] == null) return false;
        if (cooldownTimers[slot] > 0) return false;

        activeAbilities[slot].Execute(player);
        cooldownTimers[slot] = activeAbilities[slot].definition.cooldown;
        return true;
    }

    public float GetCooldownRemaining(int slot)
    {
        if (slot < 0 || slot >= 3) return 0f;
        return Mathf.Max(0, cooldownTimers[slot]);
    }

    public float GetCooldownPercent(int slot)
    {
        if (slot < 0 || slot >= 3 || activeAbilities[slot] == null) return 0f;
        return 1f - (cooldownTimers[slot] / activeAbilities[slot].definition.cooldown);
    }
}

public abstract class ActiveAbility
{
    public AbilityDefinition definition;

    public ActiveAbility(AbilityDefinition def)
    {
        definition = def;
    }

    public abstract void Execute(PlayerController player);
}

public class GenericAbility : ActiveAbility
{
    public GenericAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        Debug.Log($"Used {definition.name}");
    }
}

public class ShieldBashAbility : ActiveAbility
{
    public ShieldBashAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        Vector2 aimDir = player.GetAimDirection();
        float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        Collider2D[] hits = Physics2D.OverlapCircleAll(player.transform.position + (Vector3)aimDir * 1.5f, 2f);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(player.stats.damage * 1.5f);
                enemy.ApplyStun(1.5f);
            }
        }
        Debug.Log("Shield Bash!");
    }
}

public class WhirlwindAbility : ActiveAbility
{
    public WhirlwindAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(player.transform.position, 3f);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
                enemy.TakeDamage(player.stats.damage * 1.2f);
        }
        Debug.Log("Whirlwind!");
    }
}

public class ChargeAbility : ActiveAbility
{
    public ChargeAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        Vector2 aimDir = player.GetAimDirection();
        player.rb.linearVelocity = aimDir * 25f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(player.transform.position, 1.5f);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(player.stats.damage * 2f);
                enemy.ApplyKnockback(aimDir * 10f);
            }
        }
        Debug.Log("Charge!");
    }
}

public class MultishotAbility : ActiveAbility
{
    public MultishotAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        Vector2 aimDir = player.GetAimDirection();
        float baseAngle = Mathf.Atan2(aimDir.y, aimDir.x);
        for (int i = -1; i <= 1; i++)
        {
            float angle = baseAngle + i * 0.3f;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            SpawnProjectile(player, dir);
        }
        Debug.Log("Multishot!");
    }

    private void SpawnProjectile(PlayerController player, Vector2 dir)
    {
        GameObject proj = new GameObject("Arrow");
        proj.transform.position = player.weaponPivot.position;
        var rb = proj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.linearVelocity = dir * 20f;
        var col = proj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        proj.AddComponent<Projectile>().Initialize(player.stats.damage, dir);
    }
}

public class ExplosiveArrowAbility : ActiveAbility
{
    public ExplosiveArrowAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        Vector2 aimDir = player.GetAimDirection();
        GameObject proj = new GameObject("ExplosiveArrow");
        proj.transform.position = player.weaponPivot.position;
        var rb = proj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.linearVelocity = aimDir * 25f;
        var col = proj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        proj.AddComponent<ExplosiveProjectile>().Initialize(player.stats.damage * 2f, 3f);
        Debug.Log("Explosive Arrow!");
    }
}

public class EvasiveRollAbility : ActiveAbility
{
    public EvasiveRollAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        Vector2 rollDir = player.moveInput.magnitude > 0.1f ? player.moveInput : player.GetAimDirection();
        player.rb.linearVelocity = rollDir * 30f;
        StartCoroutine(InvulnerabilityFrames(player));
        Debug.Log("Evasive Roll!");
    }

    private System.Collections.IEnumerator InvulnerabilityFrames(PlayerController player)
    {
        player.gameObject.layer = LayerMask.NameToLayer("Invulnerable");
        yield return new WaitForSeconds(0.5f);
        player.gameObject.layer = LayerMask.NameToLayer("Player");
    }
}

public class HealAbility : ActiveAbility
{
    public HealAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        float healAmount = player.stats.maxHealth * 0.3f;
        player.Heal(healAmount);
        Debug.Log($"Heal for {healAmount}!");
    }
}

public class SmiteAbility : ActiveAbility
{
    public SmiteAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        Vector2 aimDir = player.GetAimDirection();
        Vector2 targetPos = (Vector2)player.transform.position + aimDir * 5f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, 3f);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
                enemy.TakeDamage(player.stats.damage * 2.5f);
        }
        Debug.Log("Smite!");
    }
}

public class BlessingAbility : ActiveAbility
{
    public BlessingAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        player.StartCoroutine(BlessingRoutine(player));
        Debug.Log("Blessing!");
    }

    private System.Collections.IEnumerator BlessingRoutine(PlayerController player)
    {
        float originalDamage = player.stats.damage;
        float originalArmor = player.stats.armor;
        player.stats.damage *= 1.3f;
        player.stats.armor *= 1.3f;
        yield return new WaitForSeconds(10f);
        player.stats.damage = originalDamage;
        player.stats.armor = originalArmor;
    }
}

public class BackstabAbility : ActiveAbility
{
    public BackstabAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        Vector2 aimDir = player.GetAimDirection();
        Collider2D[] hits = Physics2D.OverlapCircleAll(player.transform.position + (Vector3)aimDir * 1f, 1.5f);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                Vector2 toEnemy = (enemy.transform.position - player.transform.position).normalized;
                float dot = Vector2.Dot(-enemy.transform.right, toEnemy);
                float mult = dot > 0.5f ? 4f : 2f;
                enemy.TakeDamage(player.stats.damage * mult);
            }
        }
        Debug.Log("Backstab!");
    }
}

public class SmokeBombAbility : ActiveAbility
{
    public SmokeBombAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        GameObject smoke = new GameObject("SmokeCloud");
        smoke.transform.position = player.transform.position;
        var col = smoke.AddComponent<CircleCollider2D>();
        col.radius = 4f;
        col.isTrigger = true;
        smoke.layer = LayerMask.NameToLayer("Smoke");
        Destroy(smoke, 5f);
        player.gameObject.layer = LayerMask.NameToLayer("Stealth");
        player.StartCoroutine(ExitStealth(player));
        Debug.Log("Smoke Bomb!");
    }

    private System.Collections.IEnumerator ExitStealth(PlayerController player)
    {
        yield return new WaitForSeconds(4f);
        player.gameObject.layer = LayerMask.NameToLayer("Player");
    }
}

public class PoisonBladeAbility : ActiveAbility
{
    public PoisonBladeAbility(AbilityDefinition def) : base(def) { }

    public override void Execute(PlayerController player)
    {
        player.StartCoroutine(PoisonBuff(player));
        Debug.Log("Poison Blade!");
    }

    private System.Collections.IEnumerator PoisonBuff(PlayerController player)
    {
        var weapon = player.GetComponentInChildren<Weapon>();
        if (weapon != null) weapon.AddPoisonEffect(5f, player.stats.damage * 0.5f);
        yield return new WaitForSeconds(8f);
        if (weapon != null) weapon.RemovePoisonEffect();
    }
}

public class Projectile : MonoBehaviour
{
    private float damage;
    private Vector2 direction;

    public void Initialize(float dmg, Vector2 dir)
    {
        damage = dmg;
        direction = dir;
        Destroy(gameObject, 5f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}

public class ExplosiveProjectile : MonoBehaviour
{
    private float damage;
    private float radius;

    public void Initialize(float dmg, float rad)
    {
        damage = dmg;
        radius = rad;
        Destroy(gameObject, 5f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
                enemy.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}