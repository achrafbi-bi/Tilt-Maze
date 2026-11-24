using System;

namespace TiltMaze
{
    public class BestTimes
    {
        private readonly float[] _seconds;   // 0 = aucun record

        public BestTimes(int levelCount)
        {
            if (levelCount < 1) throw new ArgumentOutOfRangeException(nameof(levelCount));
            _seconds = new float[levelCount];
        }

        public float? Get(int level)
        {
            float value = _seconds[Index(level)];
            return value > 0f ? value : (float?)null;
        }

        // Vrai seulement si le temps est strictement meilleur, ou s'il n'y a pas encore de record.
        public bool TrySubmit(int level, float seconds)
        {
            if (!(seconds > 0f)) return false;   // refuse 0, négatif et NaN
            int i = Index(level);
            if (_seconds[i] > 0f && seconds >= _seconds[i]) return false;
            _seconds[i] = seconds;
            return true;
        }

        // Utilisé au chargement de la sauvegarde.
        public void Restore(int level, float seconds)
        {
            _seconds[Index(level)] = seconds > 0f ? seconds : 0f;
        }

        private int Index(int level)
        {
            if (level < 1 || level > _seconds.Length) throw new ArgumentOutOfRangeException(nameof(level));
            return level - 1;
        }
    }
}