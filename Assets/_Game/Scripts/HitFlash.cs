using UnityEngine;

namespace Game01
{
    [RequireComponent(typeof(Health))]
    public class HitFlash : MonoBehaviour
    {
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private Color flashColor = new Color(1f, 0.35f, 0.25f, 1f);
        [SerializeField] private float flashDuration = 0.1f;
        [SerializeField] private float punchScale = 1.12f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private Health _health;
        private MaterialPropertyBlock _propBlock;
        private Vector3 _baseScale;
        private float _timer;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _baseScale = transform.localScale;
            _propBlock = new MaterialPropertyBlock();

            if (targetRenderer == null)
            {
                targetRenderer = GetComponentInChildren<Renderer>();
            }
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDamaged += HandleDamaged;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
            }
        }

        private void HandleDamaged(float _)
        {
            _timer = flashDuration;
            ApplyColor(flashColor);
            transform.localScale = _baseScale * punchScale;
        }

        private void Update()
        {
            if (_timer <= 0f)
            {
                return;
            }

            _timer -= Time.deltaTime;
            float t = Mathf.Clamp01(_timer / flashDuration);
            transform.localScale = Vector3.Lerp(_baseScale, _baseScale * punchScale, t);

            if (_timer <= 0f)
            {
                ClearColor();
                transform.localScale = _baseScale;
            }
        }

        private void ApplyColor(Color color)
        {
            if (targetRenderer == null)
            {
                return;
            }

            targetRenderer.GetPropertyBlock(_propBlock);
            _propBlock.SetColor(BaseColorId, color);
            targetRenderer.SetPropertyBlock(_propBlock);
        }

        private void ClearColor()
        {
            if (targetRenderer == null)
            {
                return;
            }

            targetRenderer.SetPropertyBlock(null);
        }
    }
}
