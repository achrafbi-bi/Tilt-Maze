using UnityEngine;
using UnityEngine.SceneManagement;

namespace TiltMaze
{
    public static class LevelLoader
    {
        public static bool HasNext =>
            SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings;

        public static void LoadNext() => Load(SceneManager.GetActiveScene().buildIndex + 1);
        public static void Restart() => Load(SceneManager.GetActiveScene().buildIndex);
        public static void LoadMenu() => Load(0);

        private static void Load(int buildIndex)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(buildIndex);
        }
    }
}