using UnityEngine;

namespace TiltMaze
{
    public class DebugGoalButton : MonoBehaviour
    {
        public void SimulateGoal() => GameEvents.RaiseGoalReached();
    }
}