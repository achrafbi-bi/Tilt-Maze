using UnityEngine;

namespace TiltMaze
{
    public class CheckpointTrigger : MonoBehaviour
    {
        [SerializeField] private int index;

        // Used by MazeBuilder for generated checkpoints.
        public void SetIndex(int newIndex)
        {
            index = newIndex;
        }

        private void Awake()
        {
            if (!TryGetComponent(out Collider col) || !col.isTrigger)
            {
                Debug.LogError($"{name}: CheckpointTrigger needs a Collider with 'Is Trigger' on.", this);
                enabled = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent<BallRespawn>(out _)) return;
            GameEvents.RaiseCheckpointReached(index);
        }
    }
}