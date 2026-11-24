using UnityEngine;
using System;

public class GameEvents
{
    public static void RaiseGoalReached()
    {
        OnGoalReached?.Invoke();
    }
    public static event System.Action OnGoalReached;
    public static event System.Action<int> OnLevelStarted;
    public static void RaiseLevelStarted(int levelNumber)
    {
        OnLevelStarted?.Invoke(levelNumber);
    }
    public static event System.Action <int, float> OnLevelCompleted;
    public static void RaiseLevelCompleted(int levelNumber, float seconds)
    {
        OnLevelCompleted?.Invoke(levelNumber, seconds);
    }
}
