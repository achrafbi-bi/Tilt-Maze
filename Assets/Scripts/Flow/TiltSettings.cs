using UnityEngine;

namespace TiltMaze
{
    public static class TiltSettings
    {
        private const string Key = "TiltMaze.MaxTilt";

        public static float MaxTilt => TiltLimit.Clamp(PlayerPrefs.GetFloat(Key, TiltLimit.Max));

        public static void Set(float degrees)
        {
            float clamped = TiltLimit.Clamp(degrees);
            PlayerPrefs.SetFloat(Key, clamped);
            PlayerPrefs.Save();
            GameEvents.RaiseMaxTiltChanged(clamped);
        }
    }
}