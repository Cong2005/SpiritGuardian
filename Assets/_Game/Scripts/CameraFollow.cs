using UnityEngine;

namespace Game01
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 9f, -9f);
        [SerializeField] private float pitchDegrees = 45f;
        [SerializeField] private float smoothTime = 0.12f;

        private Vector3 _velocity;

        private void Start()
        {
            transform.rotation = Quaternion.Euler(pitchDegrees, 0f, 0f);

            if (target != null)
            {
                transform.position = target.position + offset;
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _velocity, smoothTime);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}
