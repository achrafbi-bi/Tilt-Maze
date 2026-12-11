using System;
using System.IO;
using UnityEngine;

namespace TiltMaze
{
    public class SessionLogger : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour tiltSource;   // le BoardTilt d'A

        private readonly SessionStats _stats = new SessionStats();
        private ITiltSource _tilt;
        private bool _recording;

        public static string FilePath =>
            Path.Combine(Application.persistentDataPath, "tiltmaze_sessions.csv");

        // Le bilan lit ce résumé juste après la fin du niveau.
        public event Action<int, SessionStats> LevelSummarized;

        private void Awake()
        {
            _tilt = tiltSource as ITiltSource;
            if (_tilt == null)
                Debug.LogError(name + " : 'tiltSource' est vide ou n'implémente pas ITiltSource", this);
            Debug.Log("CSV des séances : " + FilePath);
        }

        private void OnEnable()
        {
            GameEvents.LevelStarted += OnLevelStarted;
            GameEvents.BallFell += OnBallFell;
            GameEvents.CheckpointReached += OnCheckpointReached;
            GameEvents.LevelCompleted += OnLevelCompleted;
        }

        private void OnDisable()
        {
            GameEvents.LevelStarted -= OnLevelStarted;
            GameEvents.BallFell -= OnBallFell;
            GameEvents.CheckpointReached -= OnCheckpointReached;
            GameEvents.LevelCompleted -= OnLevelCompleted;
        }

        private void OnLevelStarted(int level)
        {
            _stats.Reset();
            _recording = true;
        }

        private void OnBallFell()
        {
            if (_recording) _stats.AddFall();
        }

        private void OnCheckpointReached(int index)
        {
            if (_recording) _stats.AddCheckpoint(index);
        }

        private void Update()
        {
            if (!_recording || _tilt == null) return;
            Vector2 angles = _tilt.CurrentAngles;
            _stats.AddSample(angles.x, angles.y, Time.deltaTime);   // 0 en pause : la pause ne fausse rien
        }

        private void OnLevelCompleted(int level, float seconds)
        {
            _recording = false;
            AppendRow(SessionCsv.Row(DateTime.Now, level, seconds, _stats, TiltSettings.MaxTilt));
            LevelSummarized?.Invoke(level, _stats);
        }

        private static void AppendRow(string row)
        {
            try
            {
                bool isNew = !File.Exists(FilePath);
                using (var writer = new StreamWriter(FilePath, true))
                {
                    if (isNew) writer.WriteLine(SessionCsv.Header);
                    writer.WriteLine(row);
                }
            }
            catch (IOException e)
            {
                Debug.LogError("Écriture du CSV impossible : " + e.Message);
            }
            catch (UnauthorizedAccessException e)
            {
                Debug.LogError("Écriture du CSV refusée : " + e.Message);
            }
        }
    }
}