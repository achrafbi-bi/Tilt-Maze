using UnityEngine;

namespace TiltMaze
{
    public class GoalTrigger : MonoBehaviour
    {
        private bool reached;

        private void Awake()
        {
            if (!TryGetComponent(out Collider col) || !col.isTrigger)
            {
                Debug.LogError($"{name}: GoalTrigger needs a Collider with 'Is Trigger' on.", this);
                enabled = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (reached) return;
            if (!other.TryGetComponent<BallRespawn>(out _)) return;
            reached = true;
            GameEvents.RaiseGoalReached();
        }
    }
}