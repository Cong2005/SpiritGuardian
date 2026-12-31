using UnityEngine;
using UnityEngine.InputSystem;

namespace Game01
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerDodge : MonoBehaviour
    {
        [Header("Dodge")]
        [SerializeField] private float dodgeSpeed = 14f;
        [SerializeField] private float dodgeDuration = 0.18f;
        [SerializeField] private float dodgeCooldown = 1f;
        [SerializeField] private bool invulnerableDuringDodge = true;

        [Header("Visual Feedback")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private float dodgeAlpha = 0.55f;

        private CharacterController _controller;
        private PlayerMovement _movement;
        private Health _health;
        private InputAction _dodgeAction;

        private Vector3 _dodgeDirection;
        private float _dodgeTimeRemaining;
        private float _nextDodgeTime;
        private Color _baseSpriteColor = Color.white;

        public bool IsDodging => _dodgeTimeRemaining > 0f;
        public float CooldownRemaining => Mathf.Max(0f, _nextDodgeTime - Time.time);

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _movement = GetComponent<PlayerMovement>();
            _health = GetComponent<Health>();

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            if (spriteRenderer != null)
            {
                _baseSpriteColor = spriteRenderer.color;
            }

            _dodgeAction = new InputAction("Dodge", InputActionType.Button, "<Keyboard>/space");
        }

        private void OnEnable()
        {
            _dodgeAction?.Enable();
        }

        private void OnDisable()
        {
            _dodgeAction?.Disable();

            if (IsDodging)
            {
                EndDodge();
            }
        }

        private void OnDestroy()
        {
            _dodgeAction?.Dispose();
        }

        private void Update()
        {
            if (IsDodging)
            {
                _dodgeTimeRemaining -= Time.deltaTime;

                Vector3 velocity = _dodgeDirection * dodgeSpeed;
                velocity.y = -2f;
                _controller.Move(velocity * Time.deltaTime);

                if (_dodgeTimeRemaining <= 0f)
                {
                    EndDodge();
                }

                return;
            }

            if (_dodgeAction != null && _dodgeAction.WasPressedThisFrame() && Time.time >= _nextDodgeTime)
            {
                StartDodge();
            }
        }

        private void StartDodge()
        {
            _dodgeDirection = _movement != null && _movement.FacingDirection.sqrMagnitude > 0.001f
                ? _movement.FacingDirection.normalized
                : Vector3.right;

            _dodgeTimeRemaining = dodgeDuration;
            _nextDodgeTime = Time.time + dodgeCooldown;

            if (_movement != null)
            {
                _movement.IsMovementLocked = true;
            }

            if (invulnerableDuringDodge && _health != null)
            {
                _health.IsInvulnerable = true;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(_baseSpriteColor.r, _baseSpriteColor.g, _baseSpriteColor.b, dodgeAlpha);
            }

            Debug.Log($"[PlayerDodge] Né! Hồi chiêu {dodgeCooldown:0.#}s.");
        }

        private void EndDodge()
        {
            _dodgeTimeRemaining = 0f;

            if (_movement != null)
            {
                _movement.IsMovementLocked = false;
            }

            if (invulnerableDuringDodge && _health != null)
            {
                _health.IsInvulnerable = false;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.color = _baseSpriteColor;
            }
        }
    }
}
