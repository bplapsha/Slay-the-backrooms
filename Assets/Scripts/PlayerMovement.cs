using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float deceleration = 25f;

    [Header("Gravity")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundedGravity = -2f;
    [SerializeField] private float terminalVelocity = -50f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Look At Mouse")]
    [SerializeField] private bool lookAtMouse = true;
    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private float maxDegreesPerSecond = 240f;
    [SerializeField] private float deadZoneDistance = 1.5f;   // радиус вокруг персонажа, где мышь игнорируется
    [SerializeField] private float deadZoneAngle = 4f;        // угловой люфт
    [SerializeField] private float mouseMoveThreshold = 2f;   // пикселей — мышь должна сдвинуться, чтобы цель обновилась

    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 currentHorizontalVelocity;
    private float currentYaw;
    private float smoothedTargetYaw;

    private Vector3 lastMousePosition;
    private bool hasLastMousePos;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        currentYaw = transform.eulerAngles.y;
        smoothedTargetYaw = currentYaw;
    }

    void Start()
    {
        lastMousePosition = Input.mousePosition;
        hasLastMousePos = true;
    }

    void Update()
    {
        // ---- Ввод ----
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 input = new Vector3(x, 0f, z);
        if (input.sqrMagnitude > 1f) input.Normalize();

        // ---- Направление относительно камеры ----
        Vector3 camForward = Vector3.forward;
        Vector3 camRight = Vector3.right;

        if (cameraTransform != null)
        {
            camForward = cameraTransform.forward;
            camForward.y = 0f;
            camForward.Normalize();

            camRight = cameraTransform.right;
            camRight.y = 0f;
            camRight.Normalize();
        }

        Vector3 moveDir = camRight * input.x + camForward * input.z;

        // ---- Плавный разгон / торможение ----
        Vector3 targetVelocity = moveDir * speed;
        float accel = (moveDir.sqrMagnitude > 0.01f) ? acceleration : deceleration;
        currentHorizontalVelocity = Vector3.MoveTowards(
            currentHorizontalVelocity, targetVelocity, accel * Time.deltaTime);

        // ---- Плавный поворот к мыши ----
        if (lookAtMouse && cameraTransform != null)
        {
            // Обновляем цель только если мышь реально сдвинулась
            Vector3 mousePos = Input.mousePosition;
            bool mouseMoved = hasLastMousePos &&
                (mousePos - lastMousePosition).sqrMagnitude >
                mouseMoveThreshold * mouseMoveThreshold;

            if (mouseMoved)
            {
                Vector3 lookDir = GetMouseDirectionOnGround();

                if (lookDir.magnitude > deadZoneDistance)
                {
                    float targetYaw = Mathf.Atan2(lookDir.x, lookDir.z) * Mathf.Rad2Deg;
                    float targetDelta = Mathf.DeltaAngle(smoothedTargetYaw, targetYaw);

                    // Сглаживаем саму цель
                    if (Mathf.Abs(targetDelta) > 0.5f)
                    {
                        smoothedTargetYaw = Mathf.MoveTowardsAngle(
                            smoothedTargetYaw, targetYaw, 360f * Time.deltaTime);
                    }
                }

                lastMousePosition = mousePos;
            }

            // Доводим текущий yaw к сглаженной цели
            float absDelta = Mathf.Abs(Mathf.DeltaAngle(currentYaw, smoothedTargetYaw));

            if (absDelta < deadZoneAngle)
            {
                currentYaw = smoothedTargetYaw;
            }
            else
            {
                float step = maxDegreesPerSecond * Time.deltaTime;
                currentYaw = Mathf.MoveTowardsAngle(currentYaw, smoothedTargetYaw, step);
            }

            transform.rotation = Quaternion.Euler(0f, currentYaw, 0f);
        }

        // ---- Гравитация ----
        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = groundedGravity;

        velocity.y += gravity * Time.deltaTime;
        velocity.y = Mathf.Max(velocity.y, terminalVelocity);

        // ---- Прыжок ----
        if (controller.isGrounded && Input.GetButtonDown("Jump"))
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        // ---- Перемещение ----
        Vector3 total = currentHorizontalVelocity + velocity;
        controller.Move(total * Time.deltaTime);
    }

    Vector3 GetMouseDirectionOnGround()
    {
        Camera cam = cameraTransform != null
            ? cameraTransform.GetComponent<Camera>()
            : Camera.main;

        if (cam == null) return Vector3.zero;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 dir = hitPoint - transform.position;
            dir.y = 0f;
            return dir;
        }

        return Vector3.zero;
    }
}