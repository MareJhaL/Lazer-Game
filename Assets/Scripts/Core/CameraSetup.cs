using UnityEngine;

namespace ThreeDLazors
{
    public class CameraSetup : MonoBehaviour
    {
        [SerializeField] private float distance = 10f;

        private void Start()
        {
            Vector3 dir = new Vector3(1f, 1f, 1f).normalized;
            transform.position = dir * distance;
            transform.LookAt(Vector3.zero);
        }
    }
}
