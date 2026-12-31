using UnityEngine;
using UnityEngine.InputSystem;

namespace Game01
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float gravity = -20f;

        [Header("References")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private bool spriteFacesRight = true;
        [SerializeField] private InputActionReference moveActionReference;

        private CharacterController _controller;
        private InputAction _fallbackMoveAction;
        private float _verticalVelocity;

        public Vector3 FacingDirection { get; private set; } = Vector3.right;
        public bool IsMovementLocked { get; set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            if (moveActionReference == null)
            {
                _fallbackMoveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
                _fallbackMoveAction.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/w")
                    .With("Down", "<Keyboard>/s")
                    .With("Left", "<Keyboard>/a")
                    .With("Right", "<Keyboard>/d");
            }
        }

        private void OnEnable()
        {
            if (moveActionReference != null && moveActionReference.action != null)
            {
                moveActionReference.action.Enable();
            }
            else
            {
                _fallbackMoveAction?.Enable();
            }
        }

        private void OnDisable()
        {
            if (moveActionReference != null && moveActionReference.action != null)
            {
                moveActionReference.action.Disable();
            }
            else
            {
                _fallbackMoveAction?.Disable();
            }
        }

        private void OnDestroy()
        {
            _fallbackMoveAction?.Dispose();
        }

        private void Update()
        {
            if (IsMovementLocked)
            {
                return;
            }

            Vector2 input = ReadMoveInput();
            Vector3 moveDirection = new Vector3(input.x, 0f, input.y);

            if (moveDirection.sqrMagnitude > 1f)
            {
                moveDirection.Normalize();
            }

            if (moveDirection.sqrMagnitude > 0.001f)
            {
                FacingDirection = moveDirection.normalized;
            }

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            else
            {
                _verticalVelocity += gravity * Time.deltaTime;
            }

            Vector3 velocity = moveDirection * moveSpeed;
            velocity.y = _verticalVelocity;

            _controller.Move(velocity * Time.deltaTime);

            if (spriteRenderer != null && Mathf.Abs(input.x) > 0.01f)
            {
                bool movingLeft = input.x < 0f;
                spriteRenderer.flipX = spriteFacesRight ? movingLeft : !movingLeft;
            }
        }

        private Vector2 ReadMoveInput()
        {
            if (moveActionReference != null && moveActionReference.action != null)
            {
                return moveActionReference.action.ReadValue<Vector2>();
            }

            if (_fallbackMoveAction != null)
            {
                return _fallbackMoveAction.ReadValue<Vector2>();
            }

            return Vector2.zero;
        }
    }
}
