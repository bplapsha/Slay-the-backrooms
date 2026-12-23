using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Anamyfuctor : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float aggroRange = 10f; // радиус агрессии
    [SerializeField] private float stopDistance = 1.8f; // ближе не подходит (чтобы не влезал в игрока)

    [Header("Movement")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float rotationSpeed = 8f;

    [Header("Gravity")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundedGravity = -2f;
    [SerializeField] private float terminalVelocity = -50f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string speedParameter = "Speed";

    private CharacterController controller;
    private Vector3 velocity;
    private int speedHash;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        // Если не назначено в инспекторе — ищем по тегу Player
        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag(playerTag);
            if (found != null) player = found.transform;
        }

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        speedHash = Animator.StringToHash(speedParameter);
    }

    void Update()
    {
        if (player == null) return;

        Vector3 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;

        // Враг видит игрока только в радиусе агрессии
        bool canSeePlayer = distance <= aggroRange;

        Vector3 moveDir = Vector3.zero;
        float currentSpeed = 0f;

        if (canSeePlayer && distance > stopDistance)
        {
            // Горизонтальное направление к игроку
            Vector3 dir = new Vector3(toPlayer.x, 0f, toPlayer.z).normalized;

            if (dir.sqrMagnitude > 0.001f)
            {
                // Поворот к игроку
                Quaternion targetRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

                // Движение вперёд (по направлению модели)
                moveDir = dir;
                currentSpeed = speed;
            }
        }

        // ---- Гравитация ----
        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = groundedGravity;

        velocity.y += gravity * Time.deltaTime;
        velocity.y = Mathf.Max(velocity.y, terminalVelocity);

        // ---- Перемещение ----
        Vector3 total = moveDir * currentSpeed + velocity;
        controller.Move(total * Time.deltaTime);

        // ---- Анимация ----
        if (animator != null)
        {
            float horizontalSpeed = new Vector3(
                velocity.x, 0f, velocity.z).magnitude;
            animator.SetFloat(speedHash, currentSpeed > 0.01f ? currentSpeed : 0f);
        }
    }

    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}