using TMPro;
using UnityEngine;

namespace TiltMaze
{
    public class SessionSummaryView : MonoBehaviour
    {
        [SerializeField] private SessionLogger logger;
        [SerializeField] private TMP_Text summaryText;

        private void Awake()
        {
            if (logger == null) Debug.LogError(name + " : le champ 'logger' est vide", this);
            if (summaryText == null) Debug.LogError(name + " : le champ 'summaryText' est vide", this);
        }

        private void OnEnable()
        {
            if (logger != null) logger.LevelSummarized += OnSummarized;
        }

        private void OnDisable()
        {
            if (logger != null) logger.LevelSummarized -= OnSummarized;
        }

        private void OnSummarized(int level, SessionStats stats)
        {
            summaryText.text = "Chutes : " + stats.Falls +
                "   Inclinaison moyenne : avant/arrière " + stats.MeanAbsPitch.ToString("F1") +
                "°, gauche/droite " + stats.MeanAbsRoll.ToString("F1") + "°";
        }
    }
}