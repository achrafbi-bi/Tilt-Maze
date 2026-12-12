using UnityEngine;

namespace TiltMaze
{
    public class BoardTilt : MonoBehaviour, ITiltSource
    {
        [SerializeField] private TiltInput tiltInput;
        [SerializeField] private float tiltSpeed = 40f; // degrees per second

        private Rigidbody body;
        private float maxAngle = TiltLimit.Max;
        private float pitch;
        private float roll;
        private float maxObserved;

        // x = forward/back, y = left/right (degrees)
        public Vector2 CurrentAngles => new Vector2(pitch, roll);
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
            maxAngle = TiltSettings.MaxTilt;
        }

        private void OnEnable()
        {
            GameEvents.OnMaxTiltChanged += HandleMaxTiltChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnMaxTiltChanged -= HandleMaxTiltChanged;
            Debug.Log($"{name}: max tilt observed = {maxObserved:F2} degrees");
        }

        private void HandleMaxTiltChanged(float degrees)
        {
            maxAngle = TiltLimit.Clamp(degrees);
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
    }
}