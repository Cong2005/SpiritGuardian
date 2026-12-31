using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game01
{
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerAttack : MonoBehaviour
    {
        [Header("Attack")]
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float attackRadius = 1.0f;
        [SerializeField] private float attackOffsetDistance = 1.15f;
        [SerializeField] private float attackCooldown = 0.3f;
        [SerializeField] private LayerMask hitMask = ~0;

        [Header("Visual Feedback")]
        [SerializeField] private Transform attackIndicator;
        [SerializeField] private float indicatorDuration = 0.12f;

        private readonly Collider[] _hitBuffer = new Collider[16];
        private readonly HashSet<Health> _hitTargets = new HashSet<Health>();

        private PlayerMovement _movement;
        private InputAction _attackAction;
        private float _nextAttackTime;
        private float _indicatorTimer;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            _attackAction = new InputAction("Attack", InputActionType.Button, "<Keyboard>/j");

            if (attackIndicator != null)
            {
                attackIndicator.gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            _attackAction?.Enable();
        }

        private void OnDisable()
        {
            _attackAction?.Disable();
        }

        private void OnDestroy()
        {
            _attackAction?.Dispose();
        }

        private void Update()
        {
            if (_indicatorTimer > 0f)
            {
                _indicatorTimer -= Time.deltaTime;
                if (_indicatorTimer <= 0f && attackIndicator != null)
                {
                    attackIndicator.gameObject.SetActive(false);
                }
            }

            if (_attackAction != null && _attackAction.WasPressedThisFrame() && Time.time >= _nextAttackTime)
            {
                PerformAttack();
            }
        }

        private void PerformAttack()
        {
            _nextAttackTime = Time.time + attackCooldown;

            Vector3 facing = _movement != null ? _movement.FacingDirection : Vector3.right;
            Vector3 hitCenter = transform.position + Vector3.up * 0.9f + facing * attackOffsetDistance;

            if (attackIndicator != null)
            {
                attackIndicator.position = hitCenter;
                attackIndicator.localScale = Vector3.one * (attackRadius * 1.4f);
                attackIndicator.gameObject.SetActive(true);
                _indicatorTimer = indicatorDuration;
            }

            _hitTargets.Clear();
            int hitCount = Physics.OverlapSphereNonAlloc(hitCenter, attackRadius, _hitBuffer, hitMask);

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = _hitBuffer[i];
                if (col == null || col.transform.IsChildOf(transform))
                {
                    continue;
                }

                Health health = col.GetComponentInParent<Health>();
                if (health != null && _hitTargets.Add(health))
                {
                    health.TakeDamage(attackDamage);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 facing = Application.isPlaying && _movement != null ? _movement.FacingDirection : Vector3.right;
            Vector3 hitCenter = transform.position + Vector3.up * 0.9f + facing * attackOffsetDistance;
            Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.7f);
            Gizmos.DrawWireSphere(hitCenter, attackRadius);
        }
    }
}
