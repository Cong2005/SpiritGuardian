using UnityEngine;

namespace Game01
{
    public class BillboardToCamera : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private bool uprightOnly = true;
        [SerializeField] private bool compensateVerticalPitch = true;

        private Vector3 _baseScale;

        private void Awake()
        {
            _baseScale = transform.localScale;

            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }
        }

        private void LateUpdate()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
                if (targetCamera == null)
                {
                    return;
                }
            }

            if (uprightOnly)
            {
                Vector3 camEuler = targetCamera.transform.rotation.eulerAngles;
                transform.rotation = Quaternion.Euler(0f, camEuler.y, 0f);

                if (compensateVerticalPitch)
                {
                    float cosPitch = Mathf.Max(Mathf.Abs(Mathf.Cos(camEuler.x * Mathf.Deg2Rad)), 0.1f);
                    transform.localScale = new Vector3(_baseScale.x, _baseScale.y / cosPitch, _baseScale.z);
                }
                else
                {
                    transform.localScale = _baseScale;
                }
            }
            else
            {
                transform.rotation = targetCamera.transform.rotation;
                transform.localScale = _baseScale;
            }
        }
    }
}
