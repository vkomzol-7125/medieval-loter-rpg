using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float detectionRange = 8f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1.5f;

    private Enemy enemy;
    private Transform player;
    private float lastAttackTime;
    private Enemy.State currentState = Enemy.State.Idle;

    private void Start()
    {
        enemy = GetComponent<Enemy>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    private void Update()
    {
        if (enemy == null || player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);

        switch (currentState)
        {
            case Enemy.State.Idle:
                if (dist <= detectionRange)
                    currentState = Enemy.State.Chase;
                break;

            case Enemy.State.Chase:
                if (dist > detectionRange * 1.5f)
                {
                    currentState = Enemy.State.Idle;
                }
                else if (dist <= attackRange)
                {
                    currentState = Enemy.State.Attack;
                }
                else
                {
                    Vector2 dir = (player.position - transform.position).normalized;
                    enemy.Move(dir);
                }
                break;

            case Enemy.State.Attack:
                if (dist > attackRange)
                {
                    currentState = Enemy.State.Chase;
                }
                else if (Time.time - lastAttackTime >= attackCooldown)
                {
                    enemy.Attack();
                    lastAttackTime = Time.time;
                }
                break;

            case Enemy.State.Stunned:
                if (!enemy.IsStunned())
                    currentState = Enemy.State.Idle;
                break;
        }
    }
}