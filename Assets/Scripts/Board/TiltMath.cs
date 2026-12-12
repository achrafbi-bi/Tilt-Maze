using UnityEngine;

namespace TiltMaze
{
    public static class TiltMath
    {
        public const float MaxAngle = TiltLimit.Max;

        public static float ClampAngle(float angle, float maxAngle)
        {
            float limit = Mathf.Clamp(maxAngle, 0f, MaxAngle);
            return Mathf.Clamp(angle, -limit, limit);
        }

        public static Vector2 ClampInput(Vector2 input)
        {
            return Vector2.ClampMagnitude(input, 1f);
        }
    }
}