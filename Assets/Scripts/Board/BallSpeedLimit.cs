using UnityEngine;

namespace TiltMaze
{
    public class BallSpeedLimit : MonoBehaviour
    {
        [SerializeField] private float maxSpeed = 8f;

        private void Awake()
        {
            if (!TryGetComponent(out Rigidbody body))
            {
                Debug.LogError($"{name}: BallSpeedLimit needs a Rigidbody on the same object.", this);
                enabled = false;
                return;
            }
            body.maxLinearVelocity = maxSpeed;
        }
    }
}