using UnityEngine;
using TiltMaze;
namespace TiltMaze
{
    public class LevelFlow : MonoBehaviour
    {
        private enum State { Playing, Completed }

        [SerializeField] private int levelNumber = 1;
        [SerializeField] private LevelTimer timer;

        private State _state = State.Playing;

        private void Awake()
        {
            if (timer == null)
                Debug.LogError(name + " : le champ 'timer' est vide", this);
            if (levelNumber < 1 || levelNumber > GameManager.LevelCount)
                Debug.LogError(name + " : 'levelNumber' doit être entre 1 et " + GameManager.LevelCount, this);
        }

        private void OnEnable() => GameEvents.OnGoalReached += OnGoalReached;
        private void OnDisable() => GameEvents.OnGoalReached -= OnGoalReached;

        private void Start()
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError(name + " : aucun GameManager dans la scène", this);
                return;
            }

            timer.StartTimer();
            GameEvents.RaiseLevelStarted(levelNumber);
            GameEvents.RaiseMaxTiltChanged(TiltSettings.MaxTilt);
        }

        private void OnGoalReached()
        {
            if (_state == State.Completed) return;
            _state = State.Completed;

            timer.StopTimer();
            float seconds = timer.Elapsed;

            BestTimes best = GameManager.Instance.BestTimes;
            if (best.TrySubmit(levelNumber, seconds))
                BestTimeStorage.Save(levelNumber, seconds);

            GameEvents.RaiseLevelCompleted(levelNumber, seconds);
        }
    }
}