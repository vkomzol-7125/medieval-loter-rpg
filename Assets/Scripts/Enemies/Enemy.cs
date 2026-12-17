using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public enum EnemyType
    {
        Goblin, Orc, Skeleton, Bandit, Wolf, Troll, Necromancer, Drake, Golem, Spider, Spirit, Boss
    }

    [Header("Stats")]
    public EnemyType enemyType;
    public float maxHealth = 50f;
    public float currentHealth;
    public float damage = 10f;
    public float moveSpeed = 3f;
    public float detectionRange = 10f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1.5f;
    public int xpReward = 25;
    public int creditReward = 10;

    public enum State { Idle, Chase, Attack, Stunned }

    [Header("Components")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public GameObject deathEffect;

    [Header("State")]
    private Transform player;
    private float lastAttackTime;
    private bool isStunned;
    private float stunEndTime;
    private bool isKnockedBack;
    private Coroutine knockbackRoutine;

    [Header("Loot")]
    public string[] possibleLootIds;

    public void Initialize(EnemyType type)
    {
        enemyType = type;
        ApplyTypeStats(type);
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        var col = GetComponent<Collider2D>();
        if (col == null)
        {
            var circleCol = gameObject.AddComponent<CircleCollider2D>();
            circleCol.radius = 0.5f;
        }

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    private void ApplyTypeStats(EnemyType type)
    {
        switch (type)
        {
            case EnemyType.Goblin:
                maxHealth = 30; damage = 8; moveSpeed = 3.5f; xpReward = 10; creditReward = 8;
                possibleLootIds = new[] { "iron_sword", "leather_armor" }; break;
            case EnemyType.Orc:
                maxHealth = 80; damage = 18; moveSpeed = 2.5f; xpReward = 35; creditReward = 20;
                possibleLootIds = new[] { "steel_sword", "chain_armor" }; break;
            case EnemyType.Skeleton:
                maxHealth = 40; damage = 12; moveSpeed = 3f; xpReward = 20; creditReward = 12;
                possibleLootIds = new[] { "iron_sword", "health_potion" }; break;
            case EnemyType.Bandit:
                maxHealth = 50; damage = 15; moveSpeed = 4f; xpReward = 25; creditReward = 25;
                possibleLootIds = new[] { "iron_bow", "leather_armor", "gold" }; break;
            case EnemyType.Wolf:
                maxHealth = 35; damage = 10; moveSpeed = 5f; xpReward = 15; creditReward = 15;
                possibleLootIds = new[] { "health_potion" }; break;
            case EnemyType.Troll:
                maxHealth = 150; damage = 25; moveSpeed = 2f; xpReward = 75; creditReward = 60;
                possibleLootIds = new[] { "health_potion", "mana_potion", "plate_armor" }; break;
            case EnemyType.Necromancer:
                maxHealth = 60; damage = 20; moveSpeed = 2.5f; xpReward = 50; creditReward = 50;
                possibleLootIds = new[] { "staff", "mana_potion" }; break;
            case EnemyType.Drake:
                maxHealth = 120; damage = 30; moveSpeed = 3f; xpReward = 60; creditReward = 40;
                possibleLootIds = new[] { "steel_sword", "health_potion", "gold" }; break;
            case EnemyType.Golem:
                maxHealth = 200; damage = 35; moveSpeed = 1.5f; xpReward = 100; creditReward = 80;
                possibleLootIds = new[] { "plate_armor", "great_sword", "gold" }; break;
            case EnemyType.Spider:
                maxHealth = 25; damage = 8; moveSpeed = 4f; xpReward = 12; creditReward = 8;
                possibleLootIds = new[] { "dagger", "poison_potion" }; break;
            case EnemyType.Spirit:
                maxHealth = 45; damage = 15; moveSpeed = 4f; xpReward = 30; creditReward = 20;
                possibleLootIds = new[] { "mana_potion", "robe" }; break;
            case EnemyType.Boss:
                maxHealth = 500; damage = 50; moveSpeed = 3f; xpReward = 500; creditReward = 500;
                possibleLootIds = new[] { "dragon_sword", "dragon_armor", "legendary_mod" }; break;
            default:
                maxHealth = 50; damage = 10; moveSpeed = 3f; xpReward = 25; creditReward = 10;
                possibleLootIds = new[] { "iron_sword" }; break;
        }
    }

    private void Update()
    {
        if (player == null) return;
        if (isStunned)
        {
            if (Time.time > stunEndTime) isStunned = false;
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= detectionRange)
        {
            if (dist <= attackRange && Time.time - lastAttackTime >= attackCooldown)
            {
                PerformAttack();
            }
            else if (dist > attackRange && !isKnockedBack)
            {
                MoveTowardsPlayer();
            }
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", rb.linearVelocity.magnitude);
        }
    }

    private void MoveTowardsPlayer()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = dir * moveSpeed;

        if (spriteRenderer != null)
            spriteRenderer.flipX = dir.x < 0;
    }

    private void PerformAttack()
    {
        lastAttackTime = Time.time;
        if (animator != null) animator.SetTrigger("Attack");

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);
        foreach (var hit in hits)
        {
            var pc = hit.GetComponent<PlayerController>();
            if (pc != null)
                pc.TakeDamage(damage);
        }
    }

    public void Move(Vector2 direction)
    {
        if (isKnockedBack) return;
        rb.linearVelocity = direction * moveSpeed;
        if (spriteRenderer != null)
            spriteRenderer.flipX = direction.x < 0;
    }

    public void Attack()
    {
        PerformAttack();
    }

    public bool IsStunned()
    {
        return isStunned && Time.time < stunEndTime;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        StartCoroutine(DamageFlash());

        if (currentHealth <= 0)
            Die();
    }

    private IEnumerator DamageFlash()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.white;
        }
    }

    public void ApplyStun(float duration)
    {
        isStunned = true;
        stunEndTime = Time.time + duration;
        rb.linearVelocity = Vector2.zero;
    }

    public void ApplyKnockback(Vector2 force)
    {
        if (knockbackRoutine != null) StopCoroutine(knockbackRoutine);
        knockbackRoutine = StartCoroutine(KnockbackRoutine(force));
    }

    private IEnumerator KnockbackRoutine(Vector2 force)
    {
        isKnockedBack = true;
        rb.linearVelocity = force;
        yield return new WaitForSeconds(0.3f);
        isKnockedBack = false;
    }

    private void Die()
    {
        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        DropLoot();
        GrantRewards();

        Destroy(gameObject);
    }

    private void DropLoot()
    {
        if (possibleLootIds == null || possibleLootIds.Length == 0) return;
        if (Random.value > 0.3f) return;

        string lootId = possibleLootIds[Random.Range(0, possibleLootIds.Length)];
        var itemDef = DataLoader.GetItem(lootId);
        if (itemDef == null) return;

        var instancedItem = LootSystem.GenerateInstancedItem(lootId);
        GameObject drop = new GameObject("LootDrop_" + lootId);
        drop.transform.position = transform.position;
        drop.AddComponent<WorldItemDrop>().Initialize(instancedItem);
    }

    private void GrantRewards()
    {
        var player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        if (player != null)
        {
            player.GetComponent<PlayerProgression>()?.AddExperience(xpReward);
            player.GetComponent<PlayerInventory>()?.AddCredits(creditReward);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}