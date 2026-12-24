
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
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float verticalLimit = 85f;

    private CharacterController controller;

    private Vector3 velocity;
    private Vector3 currentHorizontalVelocity;

    private float cameraPitch;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null)
        {
            Camera cam = GetComponentInChildren<Camera>();

            if (cam != null)
                cameraTransform = cam.transform;
        }

        if (cameraTransform != null)
        {
            cameraPitch = cameraTransform.localEulerAngles.x;

            if (cameraPitch > 180f)
                cameraPitch -= 360f;
        }
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleMovement();
        HandleMouseLook();
        HandleGravity();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void HandleMovement()
    {
        // A/D - влево и вправо
        // W/S - вперед и назад
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(x, 0f, z);

        if (input.sqrMagnitude > 1f)
            input.Normalize();

        Vector3 moveDir =
            transform.right * input.x +
            transform.forward * input.z;

        Vector3 targetVelocity = moveDir * speed;

        float accel = input.sqrMagnitude > 0.01f
            ? acceleration
            : deceleration;

        currentHorizontalVelocity = Vector3.MoveTowards(
            currentHorizontalVelocity,
            targetVelocity,
            accel * Time.deltaTime
        );
    }

    private void HandleMouseLook()
    {
        if (cameraTransform == null)
            return;

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Поворот персонажа вправо и влево
        transform.Rotate(Vector3.up * mouseX);

        // Поворот камеры вверх и вниз
        cameraPitch -= mouseY;

        cameraPitch = Mathf.Clamp(
            cameraPitch,
            -verticalLimit,
            verticalLimit
        );

        cameraTransform.localRotation = Quaternion.Euler(
            cameraPitch,
            0f,
            0f
        );
    }

    private void HandleGravity()
    {
        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = groundedGravity;

        velocity.y += gravity * Time.deltaTime;
        velocity.y = Mathf.Max(velocity.y, terminalVelocity);

        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }

        Vector3 totalVelocity =
            currentHorizontalVelocity + velocity;

        controller.Move(totalVelocity * Time.deltaTime);
    }
}
