using UnityEngine;

namespace TiltMaze
{
    public class BallRespawn : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform[] checkpoints;
        [SerializeField] private float verticalOffset = 0.5f;

        private readonly CheckpointTracker tracker = new CheckpointTracker();
        private Rigidbody body;

        public void Configure(Transform newSpawnPoint, Transform[] newCheckpoints)
        {
            spawnPoint = newSpawnPoint;
            checkpoints = newCheckpoints;
            tracker.Reset();
        }

        private void Awake()
        {
            if (!TryGetComponent(out body))
            {
                Debug.LogError($"{name}: BallRespawn needs a Rigidbody on the same object.", this);
                enabled = false;
                return;
            }
            if (spawnPoint == null)
            {
                Debug.LogError($"{name}: BallRespawn is missing the 'spawnPoint' reference.", this);
                enabled = false;
                return;
            }
            if (checkpoints == null || checkpoints.Length == 0)
            {
                Debug.LogError($"{name}: BallRespawn 'checkpoints' is empty.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            GameEvents.CheckpointReached += OnCheckpointReached;
            GameEvents.BallFell += Respawn;
        }

        private void OnDisable()
        {
            GameEvents.CheckpointReached -= OnCheckpointReached;
            GameEvents.BallFell -= Respawn;
        }

        private void OnCheckpointReached(int index)
        {
            tracker.Reach(index);
        }

        private void Respawn()
        {
            Transform target = spawnPoint;
            int last = tracker.LastIndex;
            if (last >= 0 && last < checkpoints.Length) target = checkpoints[last];

            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = target.position + Vector3.up * verticalOffset;
        }
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("FallZone"))
            {
                Debug.Log("Chue détectée");
                GameEvents.RaiseBallFell();
            }
        }
    }
}