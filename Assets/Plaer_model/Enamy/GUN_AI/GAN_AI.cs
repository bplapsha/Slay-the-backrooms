
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GUN_AI : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float attackRange = 2f;

    [Header("Movement")]
    [SerializeField] private float patrolRadius = 10f;
    [SerializeField] private float patrolWaitTime = 3f;

    [Header("Attack")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 1.5f;

    private NavMeshAgent agent;

    private Vector3 startPosition;
    private float waitTimer;
    private float nextAttackTime;

    private enum EnemyState
    {
        Patrol,
        Chase,
        Attack
    }

    private EnemyState currentState = EnemyState.Patrol;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        startPosition = transform.position;
    }

    private void Start()
    {
        // Ищем игрока автоматически
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        Patrol();
    }

    private void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        switch (currentState)
        {
            case EnemyState.Patrol:
                HandlePatrol(distance);
                break;

            case EnemyState.Chase:
                HandleChase(distance);
                break;

            case EnemyState.Attack:
                HandleAttack(distance);
                break;
        }
    }

    // ПАТРУЛИРОВАНИЕ
    private void HandlePatrol(float distance)
    {
        if (distance <= detectionRange)
        {
            currentState = EnemyState.Chase;
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= patrolWaitTime)
            {
                Patrol();
                waitTimer = 0f;
            }
        }
    }

    private void Patrol()
    {
        Vector3 randomPoint = Random.insideUnitSphere * patrolRadius;
        randomPoint += startPosition;

        if (NavMesh.SamplePosition(
            randomPoint,
            out NavMeshHit hit,
            patrolRadius,
            NavMesh.AllAreas))
        {
            agent.isStopped = false;
            agent.SetDestination(hit.position);
        }
    }

    // ПРЕСЛЕДОВАНИЕ
    private void HandleChase(float distance)
    {
        if (distance > detectionRange * 1.5f)
        {
            currentState = EnemyState.Patrol;
            Patrol();
            return;
        }

        if (distance <= attackRange)
        {
            currentState = EnemyState.Attack;
            agent.isStopped = true;
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    // АТАКА
    private void HandleAttack(float distance)
    {
        if (distance > attackRange)
        {
            currentState = EnemyState.Chase;
            agent.isStopped = false;
            return;
        }

        // Поворачиваемся к игроку
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                8f * Time.deltaTime
            );
        }

        // Наносим урон с задержкой
        if (Time.time >= nextAttackTime)
        {
            PlayerHealth health =
                player.GetComponent<PlayerHealth>();

            if (health != null)
                health.TakeDamage(damage);

            nextAttackTime = Time.time + attackCooldown;
        }
    }
}
