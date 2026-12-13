using UnityEngine;
using UnityEngine.InputSystem;

namespace TiltMaze
{
    public class FrameRateTester : MonoBehaviour
    {
        private void Start()
        {
            QualitySettings.vSyncCount = 0;
        }

        private void Update()
        {
            if (Keyboard.current == null) return;
            if (Keyboard.current.digit1Key.wasPressedThisFrame) SetRate(30);
            if (Keyboard.current.digit2Key.wasPressedThisFrame) SetRate(144);
            if (Keyboard.current.digit3Key.wasPressedThisFrame) SetRate(-1);
        }

        private void SetRate(int fps)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = fps;
            Debug.Log($"FrameRateTester: targetFrameRate = {fps}");
        }
    }
}