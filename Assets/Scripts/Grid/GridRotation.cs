using UnityEngine;

namespace ThreeDLazors
{
    public class GridRotation : MonoBehaviour
    {
        [SerializeField] private float duration = 0.3f;
        [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        public bool IsRotating { get; private set; }

        private void Update()
        {
            if (IsRotating) return;

            if (Input.GetKeyDown(KeyCode.Q))
                StartRotation(-90f);
            else if (Input.GetKeyDown(KeyCode.E))
                StartRotation(90f);
        }

        private void StartRotation(float deltaAngle)
        {
            StartCoroutine(RotationRoutine(deltaAngle));
        }

        private System.Collections.IEnumerator RotationRoutine(float deltaAngle)
        {
            IsRotating = true;
            Quaternion startRot = transform.rotation;
            Quaternion endRot = startRot * Quaternion.Euler(0f, deltaAngle, 0f);

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = curve.Evaluate(Mathf.Clamp01(elapsed / duration));
                transform.rotation = Quaternion.Slerp(startRot, endRot, t);
                yield return null;
            }

            transform.rotation = endRot;
            IsRotating = false;
        }
    }
}
