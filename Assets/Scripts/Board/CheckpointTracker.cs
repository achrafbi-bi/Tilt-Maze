namespace TiltMaze
{
    public class CheckpointTracker
    {
        public int LastIndex { get; private set; } = -1;

        public bool Reach(int index)
        {
            if (index <= LastIndex) return false;
            LastIndex = index;
            return true;
        }

        public void Reset()
        {
            LastIndex = -1;
        }
    }
}