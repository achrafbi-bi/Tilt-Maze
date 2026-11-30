using UnityEngine;
using UnityEngine.InputSystem;

namespace TiltMaze
{
    public class TiltInput : MonoBehaviour
    {
        [SerializeField] private InputActionReference tiltAction;

        public Vector2 Value
        {
            get
            {
                if (tiltAction == null) return Vector2.zero;
                return TiltMath.ClampInput(tiltAction.action.ReadValue<Vector2>());
            }
        }

        private void Awake()
        {
            if (tiltAction == null)
            {
                Debug.LogError($"{name}: TiltInput is missing the 'tiltAction' reference.", this);
            }
        }

        private void OnEnable()
        {
            if (tiltAction != null) tiltAction.action.Enable();
        }

        private void OnDisable()
        {
            if (tiltAction != null) tiltAction.action.Disable();
        }
    }
}