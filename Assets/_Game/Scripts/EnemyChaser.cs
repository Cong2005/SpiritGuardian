using UnityEngine;

namespace Game01
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(CharacterController))]
    public class EnemyChaser : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Movement & Attack")]
        [SerializeField] private float moveSpeed = 3.2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float attackRange = 1.4f;
        [SerializeField] private float attackDamage = 15f;
        [SerializeField] private float attackCooldown = 1.0f;

        [Header("Visual (Optional)")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        private CharacterController _controller;
        private Health _targetHealth;
        private float _verticalVelocity;
        private float _nextAttackTime;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }
        }

        private void Start()
        {
            if (target == null)
            {
                FindTarget();
            }
            else
            {
                _targetHealth = target.GetComponent<Health>();
            }
        }

        private void Update()
        {
            if (target == null)
            {
                FindTarget();
                if (target == null)
                {
                    return;
                }
            }

            if (_targetHealth == null)
            {
                _targetHealth = target.GetComponent<Health>();
            }

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            else
            {
                _verticalVelocity += gravity * Time.deltaTime;
            }

            Vector3 moveVelocity = Vector3.zero;
            if (distance > attackRange && distance > 0.01f)
            {
                Vector3 dir = toTarget / distance;
                moveVelocity = dir * moveSpeed;

                if (spriteRenderer != null && Mathf.Abs(dir.x) > 0.01f)
                {
                    spriteRenderer.flipX = dir.x < 0f;
                }
            }
            else if (Time.time >= _nextAttackTime)
            {
                TryAttack();
            }

            moveVelocity.y = _verticalVelocity;
            _controller.Move(moveVelocity * Time.deltaTime);
        }

        private void TryAttack()
        {
            if (_targetHealth == null || _targetHealth.IsDead)
            {
                return;
            }

            _nextAttackTime = Time.time + attackCooldown;
            Debug.Log($"[EnemyChaser] {name} tấn công {target.name} gây {attackDamage} sát thương.");
            _targetHealth.TakeDamage(attackDamage);
        }

        private void FindTarget()
        {
            PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
            if (player != null)
            {
                target = player.transform;
                _targetHealth = player.GetComponent<Health>();
            }
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            _targetHealth = newTarget != null ? newTarget.GetComponent<Health>() : null;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.95f, 0.25f, 0.25f, 0.7f);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.8f, attackRange);
        }
    }
}
