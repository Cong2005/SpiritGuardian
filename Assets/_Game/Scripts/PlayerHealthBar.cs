using UnityEngine;
using UnityEngine.UI;

namespace Game01
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField] private Health targetHealth;
        [SerializeField] private RectTransform fillRect;
        [SerializeField] private Image fillImage;
        [SerializeField] private Text valueText;

        [Header("Colors")]
        [SerializeField] private Color highColor = new Color(0.25f, 0.82f, 0.38f, 1f);
        [SerializeField] private Color midColor = new Color(0.95f, 0.78f, 0.22f, 1f);
        [SerializeField] private Color lowColor = new Color(0.90f, 0.25f, 0.22f, 1f);

        private void OnEnable()
        {
            if (targetHealth != null)
            {
                targetHealth.OnHealthChanged += HandleHealthChanged;
            }
        }

        private void OnDisable()
        {
            if (targetHealth != null)
            {
                targetHealth.OnHealthChanged -= HandleHealthChanged;
            }
        }

        private void Start()
        {
            if (targetHealth != null)
            {
                HandleHealthChanged(targetHealth.CurrentHealth, targetHealth.MaxHealth);
            }
        }

        public void SetTarget(Health health)
        {
            if (targetHealth != null)
            {
                targetHealth.OnHealthChanged -= HandleHealthChanged;
            }

            targetHealth = health;

            if (isActiveAndEnabled && targetHealth != null)
            {
                targetHealth.OnHealthChanged += HandleHealthChanged;
                HandleHealthChanged(targetHealth.CurrentHealth, targetHealth.MaxHealth);
            }
        }

        private void HandleHealthChanged(float current, float max)
        {
            float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;

            if (fillRect != null)
            {
                fillRect.anchorMax = new Vector2(ratio, 1f);
                fillRect.offsetMax = Vector2.zero;
            }

            if (fillImage != null)
            {
                if (ratio > 0.5f)
                {
                    fillImage.color = highColor;
                }
                else if (ratio > 0.25f)
                {
                    fillImage.color = midColor;
                }
                else
                {
                    fillImage.color = lowColor;
                }
            }

            if (valueText != null)
            {
                valueText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
            }
        }
    }
}
