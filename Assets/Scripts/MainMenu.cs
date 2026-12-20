using System.Text;
using TMPro;
using UnityEngine;

namespace TiltMaze
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private TMP_Text recordsText;

        private void Awake()
        {
            if (recordsText == null) Debug.LogError(name + " : le champ 'recordsText' est vide", this);
        }

        private void Start() => RefreshRecords();

        public void Play() => LevelLoader.LoadNext(); 
        public void Quit() => AppQuit.Quit();

        public void ClearRecords()
        {
            BestTimeStorage.ClearAll(GameManager.Instance.BestTimes, GameManager.LevelCount);
            RefreshRecords();
        }

        private void RefreshRecords()
        {
            if (recordsText == null) return; // l'erreur est déjà signalée dans Awake

            var text = new StringBuilder();
            for (int level = 1; level <= GameManager.LevelCount; level++)
            {
                text.AppendLine("Niveau " + level + " : " +
                    TimeFormat.Format(GameManager.Instance.BestTimes.Get(level)));
            }
            recordsText.text = text.ToString();
        }
    }
}