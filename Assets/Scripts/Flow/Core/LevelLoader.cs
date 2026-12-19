using UnityEngine;
using UnityEngine.SceneManagement;

namespace TiltMaze
{
    public class LevelLoader : MonoBehaviour
    {
        public static bool HasNext =>
            SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings;

        public static void LoadNext() => Load(SceneManager.GetActiveScene().buildIndex + 1);
        public static void Restart() => Load(SceneManager.GetActiveScene().buildIndex);
        public static void LoadMenu() => Load(0);

        public void LoadNextButton()
        {
            if (HasNext)
                LoadNext();
            else
                LoadMenu();
        }

        public void RestartButton() => Restart();
        public void LoadMenuButton() => LoadMenu();

        private static void Load(int buildIndex)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(buildIndex);
        }
    }
}