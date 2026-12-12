using UnityEngine;

namespace TiltMaze
{
    public class HoleTrigger : MonoBehaviour
    {
        private void Awake()
        {
            if (!TryGetComponent(out Collider col) || !col.isTrigger)
            {
                Debug.LogError($"{name}: HoleTrigger needs a Collider with 'Is Trigger' on.", this);
                enabled = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent<BallRespawn>(out _)) return;
            GameEvents.RaiseBallFell();
        }
    }
}