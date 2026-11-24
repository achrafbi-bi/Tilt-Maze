using UnityEngine;
using System;

public class GameEvents
{
    public static void RaiseGoalReached()
    {
        OnGoalReached?.Invoke();
    }
    public static event System.Action OnGoalReached;
}
