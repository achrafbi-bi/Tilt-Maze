using UnityEngine;

namespace TiltMaze
{
    public class DebugGoalButton : MonoBehaviour
    {
        public void SimulateGoal() {
            Debug.Log("Button simulé");
            GameEvents.RaiseGoalReached();
        }
    }
    

}