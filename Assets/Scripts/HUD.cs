using TMPro;
using UnityEngine;

namespace TiltMaze
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private LevelTimer timer;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text bestText;

        private int _lastHundredths = -1;

        private void Awake()
        {
            if (timer == null) Debug.LogError(name + " : le champ 'timer' est vide", this);
            if (timerText == null) Debug.LogError(name + " : le champ 'timerText' est vide", this);
            if (bestText == null) Debug.LogError(name + " : le champ 'bestText' est vide", this);
        }

        private void OnEnable()
        {
            GameEvents.OnLevelStarted += RefreshBest;
            GameEvents.OnLevelCompleted += OnLevelCompleted;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelStarted -= RefreshBest;
            GameEvents.OnLevelCompleted -= OnLevelCompleted;
        }

        private void RefreshBest(int level)
        {
            bestText.text = "Record : " + TimeFormat.Format(GameManager.Instance.BestTimes.Get(level));
        }

        private void OnLevelCompleted(int level, float seconds) => RefreshBest(level);

        private void Update()
        {
            int hundredths = (int)(timer.Elapsed * 100f);
            if (hundredths == _lastHundredths) return;   // pas de texte reconstruit si rien n'a changé
            _lastHundredths = hundredths;
            timerText.text = TimeFormat.Format(timer.Elapsed);
        }
    }
}