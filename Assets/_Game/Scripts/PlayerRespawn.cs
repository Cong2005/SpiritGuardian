using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game01
{
    [RequireComponent(typeof(Health))]
    public class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private float reloadDelay = 0.6f;

        private Health _health;
        private PlayerMovement _movement;
        private PlayerAttack _attack;
        private PlayerDodge _dodge;
        private bool _isReloading;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _movement = GetComponent<PlayerMovement>();
            _attack = GetComponent<PlayerAttack>();
            _dodge = GetComponent<PlayerDodge>();
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDied += HandleDied;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDied -= HandleDied;
            }
        }

        private void HandleDied()
        {
            if (_isReloading)
            {
                return;
            }

            _isReloading = true;
            Debug.Log($"[PlayerRespawn] Người chơi đã hết máu. Chơi lại sau {reloadDelay:0.##}s...");

            if (_movement != null)
            {
                _movement.IsMovementLocked = true;
            }

            if (_attack != null)
            {
                _attack.enabled = false;
            }

            if (_dodge != null)
            {
                _dodge.enabled = false;
            }

            StartCoroutine(ReloadSceneAfterDelay());
        }

        private IEnumerator ReloadSceneAfterDelay()
        {
            yield return new WaitForSecondsRealtime(reloadDelay);
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
        }
    }
}
