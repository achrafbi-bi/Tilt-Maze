using System;

namespace TiltMaze
{
    public class SessionStats
    {
        private float _weightedPitch;
        private float _weightedRoll;
        private float _time;

        public int Falls { get; private set; }
        public int HighestCheckpoint { get; private set; }
        public float MeanAbsPitch => _time > 0f ? _weightedPitch / _time : 0f;
        public float MeanAbsRoll => _time > 0f ? _weightedRoll / _time : 0f;

        public void AddFall() => Falls++;

        public void AddCheckpoint(int index)
        {
            if (index > HighestCheckpoint) HighestCheckpoint = index;
        }

        public void AddSample(float pitchDegrees, float rollDegrees, float deltaTime)
        {
            if (!(deltaTime > 0f)) return;
            _weightedPitch += Math.Abs(pitchDegrees) * deltaTime;
            _weightedRoll += Math.Abs(rollDegrees) * deltaTime;
            _time += deltaTime;
        }

        public void Reset()
        {
            Falls = 0;
            HighestCheckpoint = 0;
            _weightedPitch = 0f;
            _weightedRoll = 0f;
            _time = 0f;
        }
    }
}