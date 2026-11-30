using UnityEngine;

namespace TiltMaze
{
    public class BoardTilt : MonoBehaviour
    {
        [SerializeField] private TiltInput tiltInput;
        [SerializeField] private float maxAngle = 15f;
        [SerializeField] private float tiltSpeed = 40f; // degrees per second

        private Rigidbody body;
        private float pitch;
        private float roll;
        private float maxObserved;

        public float CurrentTilt => Mathf.Max(Mathf.Abs(pitch), Mathf.Abs(roll));

        private void Awake()
        {
            if (!TryGetComponent(out body))
            {
                Debug.LogError($"{name}: BoardTilt needs a Rigidbody on the same object.", this);
                enabled = false;
                return;
            }
            if (tiltInput == null)
            {
                Debug.LogError($"{name}: BoardTilt is missing the 'tiltInput' reference.", this);
                enabled = false;
                return;
            }
            maxAngle = Mathf.Clamp(maxAngle, 0f, TiltMath.MaxAngle);
        }

        private void FixedUpdate()
        {
            Vector2 input = tiltInput.Value;
            float targetPitch = input.y * maxAngle;
            float targetRoll = -input.x * maxAngle;
            float step = tiltSpeed * Time.fixedDeltaTime;

            pitch = TiltMath.ClampAngle(Mathf.MoveTowards(pitch, targetPitch, step), maxAngle);
            roll = TiltMath.ClampAngle(Mathf.MoveTowards(roll, targetRoll, step), maxAngle);

            maxObserved = Mathf.Max(maxObserved, Mathf.Abs(pitch), Mathf.Abs(roll));
            body.MoveRotation(Quaternion.Euler(pitch, 0f, roll));
        }

        private void OnDisable()
        {
            Debug.Log($"{name}: max tilt observed = {maxObserved:F2} degrees");
        }
    }
}