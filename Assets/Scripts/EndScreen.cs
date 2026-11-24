using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TiltMaze
{
    public class EndScreen : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private Button nextButton;
        [SerializeField] private GameObject finalMessage;   // visible après le dernier niveau seulement

        private void Awake()
        {
            if (panel == null) Debug.LogError(name + " : le champ 'panel' est vide", this);
            if (resultText == null) Debug.LogError(name + " : le champ 'resultText' est vide", this);
            if (nextButton == null) Debug.LogError(name + " : le champ 'nextButton' est vide", this);
            if (finalMessage == null) Debug.LogError(name + " : le champ 'finalMessage' est vide", this);
            if (panel != null) panel.SetActive(false);
        }

        private void OnEnable() => GameEvents.OnLevelCompleted += OnLevelCompleted;
        private void OnDisable() => GameEvents.OnLevelCompleted -= OnLevelCompleted;

        private void OnLevelCompleted(int level, float seconds)
        {
            float? best = GameManager.Instance.BestTimes.Get(level);
            bool isRecord = best.HasValue && Mathf.Approximately(best.Value, seconds);

            resultText.text = "Temps : " + TimeFormat.Format(seconds) +
                (isRecord ? "  Nouveau record !" : "  Record : " + TimeFormat.Format(best));

            nextButton.gameObject.SetActive(LevelLoader.HasNext);
            finalMessage.SetActive(!LevelLoader.HasNext);
            panel.SetActive(true);
        }

        // Boutons : à relier dans l'événement OnClick.
        public void Next() => LevelLoader.LoadNext();
        public void Restart() => LevelLoader.Restart();
        public void Menu() => LevelLoader.LoadMenu();
    }
}