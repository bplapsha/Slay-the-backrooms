using UnityEngine;
using UnityEngine.InputSystem;

namespace Slap.Player
{
    /// <summary>
    /// Keyboard/mouse input bridge.
    /// Uses PlayerInput actions when available; falls back to built-in keyboard/mouse bindings.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchHeld { get; private set; }
        public bool AimHeld { get; private set; }
        public bool AttackHeld { get; private set; }

        [SerializeField] private PlayerInput playerInput;

        private InputAction _moveAction;
        private InputAction _lookAction;
        private InputAction _jumpAction;
        private InputAction _sprintAction;
        private InputAction _crouchAction;
        private InputAction _aimAction;
        private InputAction _attackAction;
        private InputActionAsset _ownedAsset;

        private void Awake()
        {
            if (playerInput == null)
            {
                playerInput = GetComponent<PlayerInput>();
            }

            if (playerInput != null && playerInput.actions != null)
            {
                BindActions(playerInput.actions);
            }
            else
            {
                BuildFallbackActions();
            }
        }

        private void OnEnable()
        {
            EnableActions();
            _jumpAction.performed += OnJumpPerformed;
            _attackAction.performed += OnAttackPerformed;
        }

        private void OnDisable()
        {
            _jumpAction.performed -= OnJumpPerformed;
            _attackAction.performed -= OnAttackPerformed;
            DisableActions();
        }

        private void OnDestroy()
        {
            if (_ownedAsset != null)
            {
                _ownedAsset.Disable();
                Destroy(_ownedAsset);
            }
        }

        private void Update()
        {
            Move = _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
            Look = _lookAction != null ? _lookAction.ReadValue<Vector2>() : Vector2.zero;
            SprintHeld = _sprintAction != null && _sprintAction.IsPressed();
            CrouchHeld = _crouchAction != null && _crouchAction.IsPressed();
            AimHeld = _aimAction != null && _aimAction.IsPressed();
            AttackHeld = _attackAction != null && _attackAction.IsPressed();
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            JumpPressed = true;
        }

        private void OnAttackPerformed(InputAction.CallbackContext context)
        {
            AttackPressed = true;
        }

        // UnityEvent-friendly
        public void ConsumeJump()
        {
            JumpPressed = false;
        }

        // UnityEvent-friendly
        public void ConsumeAttack()
        {
            AttackPressed = false;
        }

        private void BindActions(InputActionAsset actions)
        {
            _moveAction = actions.FindAction("Move", true);
            _lookAction = actions.FindAction("Look", true);
            _jumpAction = actions.FindAction("Jump", true);
            _sprintAction = actions.FindAction("Sprint", true);
            _crouchAction = actions.FindAction("Crouch", true);
            _attackAction = actions.FindAction("Attack", true);

            // "Aim" may be absent in older asset versions.
            _aimAction = actions.FindAction("Aim", false);
            if (_aimAction == null)
            {
                _aimAction = new InputAction("Aim", InputActionType.Button);
                _aimAction.AddBinding("<Mouse>/rightButton");
            }
        }

        private void BuildFallbackActions()
        {
            _ownedAsset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap map = new InputActionMap("Player");
            _ownedAsset.AddActionMap(map);

            _moveAction = map.AddAction("Move", InputActionType.Value);
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            _lookAction = map.AddAction("Look", InputActionType.Value, "<Pointer>/delta");
            _lookAction.AddBinding("<Mouse>/delta");

            _jumpAction = map.AddAction("Jump", InputActionType.Button, "<Keyboard>/space");
            _jumpAction.AddBinding("<Keyboard>/space");

            _sprintAction = map.AddAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
            _sprintAction.AddBinding("<Keyboard>/leftShift");

            _crouchAction = map.AddAction("Crouch", InputActionType.Button, "<Keyboard>/leftCtrl");
            _crouchAction.AddBinding("<Keyboard>/leftCtrl");

            _aimAction = map.AddAction("Aim", InputActionType.Button, "<Mouse>/rightButton");
            _aimAction.AddBinding("<Mouse>/rightButton");

            _attackAction = map.AddAction("Attack", InputActionType.Button, "<Mouse>/leftButton");
            _attackAction.AddBinding("<Mouse>/leftButton");
        }

        private void EnableActions()
        {
            _moveAction?.Enable();
            _lookAction?.Enable();
            _jumpAction?.Enable();
            _sprintAction?.Enable();
            _crouchAction?.Enable();
            _aimAction?.Enable();
            _attackAction?.Enable();
        }

        private void DisableActions()
        {
            _moveAction?.Disable();
            _lookAction?.Disable();
            _jumpAction?.Disable();
            _sprintAction?.Disable();
            _crouchAction?.Disable();
            _aimAction?.Disable();
            _attackAction?.Disable();
        }
    }
}
