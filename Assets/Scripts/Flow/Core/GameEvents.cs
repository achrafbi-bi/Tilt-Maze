using System;

namespace TiltMaze
{
    public static class GameEvents
    {
        public static event Action<bool> OnPauseChanged;
        public static event Action<float> OnMaxTiltChanged;
        public static event Action OnGoalReached;
        public static event Action<int> OnLevelStarted;
        public static event Action<int, float> OnLevelCompleted;

        public static event Action<int> LevelStarted;
        public static event Action BallFell;
        public static event Action<int> CheckpointReached;
        public static event Action<int, float> LevelCompleted;

        public static void RaiseMaxTiltChanged(float degrees)
        {
            OnMaxTiltChanged?.Invoke(degrees);
        }

        public static void RaisePauseChanged(bool isPaused)
        {
            OnPauseChanged?.Invoke(isPaused);
        }

        public static void RaiseGoalReached()
        {
            OnGoalReached?.Invoke();
        }

        public static void RaiseLevelStarted(int levelNumber)
        {
            OnLevelStarted?.Invoke(levelNumber);
            LevelStarted?.Invoke(levelNumber);
        }

        public static void RaiseLevelCompleted(int levelNumber, float seconds)
        {
            OnLevelCompleted?.Invoke(levelNumber, seconds);
            LevelCompleted?.Invoke(levelNumber, seconds);
        }

        public static void RaiseBallFell()
        {
            BallFell?.Invoke();
        }

        public static void RaiseCheckpointReached(int index)
        {
            CheckpointReached?.Invoke(index);
        }
    }
}