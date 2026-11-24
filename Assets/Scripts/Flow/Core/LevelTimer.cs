using UnityEngine;

namespace TiltMaze
{
    public class LevelTimer : MonoBehaviour
    {
        public float Elapsed { get; private set; }
        public bool Running { get; private set; }

        public void StartTimer()
        {
            Elapsed = 0f;
            Running = true;
        }

        public void StopTimer() => Running = false;

        private void Update()
        {
            if (Running) Elapsed += Time.deltaTime;
        }
    }
}