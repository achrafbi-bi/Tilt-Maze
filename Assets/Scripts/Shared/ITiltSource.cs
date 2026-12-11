using UnityEngine;

namespace TiltMaze
{
    public interface ITiltSource
    {
        // Degrés : x = avant/arrière, y = gauche/droite.
        Vector2 CurrentAngles { get; }
    }
}