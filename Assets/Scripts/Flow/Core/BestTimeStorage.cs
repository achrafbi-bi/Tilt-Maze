using UnityEngine;

namespace TiltMaze
{
    public  class BestTimeStorage : MonoBehaviour
    {
        private static string Key(int level) => "TiltMaze.BestTime.Level" + level;

        public static void LoadInto(BestTimes times, int levelCount)
        {
            for (int level = 1; level <= levelCount; level++)
            {
                if (PlayerPrefs.HasKey(Key(level)))
                    times.Restore(level, PlayerPrefs.GetFloat(Key(level)));
            }
        }

        public static void Save(int level, float seconds)
        {
            PlayerPrefs.SetFloat(Key(level), seconds);
            PlayerPrefs.Save();
        }

        public static void ClearAll(BestTimes times, int levelCount)
        {
            for (int level = 1; level <= levelCount; level++)
            {
                PlayerPrefs.DeleteKey(Key(level));
                times.Restore(level, 0f);
            }
            PlayerPrefs.Save();
        }
    }
}