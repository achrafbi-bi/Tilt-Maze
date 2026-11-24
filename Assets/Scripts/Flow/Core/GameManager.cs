using UnityEngine;

namespace TiltMaze
{
    public class GameManager : MonoBehaviour
    {
        public const int LevelCount = 3;

        public static GameManager Instance { get; private set; }
        public BestTimes BestTimes { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);  
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            BestTimes = new BestTimes(LevelCount);
            BestTimeStorage.LoadInto(BestTimes, LevelCount);
            Debug.Log("GameManager créé (id " + GetInstanceID() + ")", this);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}