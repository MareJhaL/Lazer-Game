using UnityEngine;

namespace ThreeDLazors
{
    public class GridRotation : MonoBehaviour
    {
        [SerializeField] private float duration = 0.6f;
        [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private WireframeGenerator wireframe;

        public bool IsRotating { get; private set; }
        private int currentState;

        private void Start()
        {
            if (wireframe == null)
                wireframe = GetComponentInChildren<WireframeGenerator>();
            currentState = wireframe != null ? wireframe.CurrentState : 0;
        }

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
            if (wireframe == null) return;

            int dir = deltaAngle > 0f ? 1 : -1;
            int newState = ((currentState + dir) + 4) % 4;
            StartCoroutine(RotationRoutine(deltaAngle, newState));
        }

        private System.Collections.IEnumerator RotationRoutine(float deltaAngle, int newState)
        {
            IsRotating = true;

            var transition = wireframe.GetTransition(newState);

            Quaternion startRot = transform.rotation;
            Quaternion endRot = startRot * Quaternion.Euler(0f, deltaAngle, 0f);

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = curve.Evaluate(Mathf.Clamp01(elapsed / duration));
                transform.rotation = Quaternion.Slerp(startRot, endRot, t);

                // 一个面淡出，一个面淡入，其余四个保持不变
                wireframe.SetFaceAlpha(transition.fadeOut, 1f - t);
                wireframe.SetFaceAlpha(transition.fadeIn, t);

                yield return null;
            }

            transform.rotation = endRot;

            // 最终状态锁定
            wireframe.SetFaceAlpha(transition.fadeOut, 0f);
            wireframe.SetFaceAlpha(transition.fadeIn, 1f);

            currentState = newState;
            wireframe.SetCurrentState(newState);
            IsRotating = false;
        }
    }
}
