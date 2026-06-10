using UnityEngine;

public static class TurnBackResolver
{
    public static bool ShouldTurnBack(
        Vector3 previousDirection,
        Vector3 currentDirection,
        float threshold = 135f
    )
    {
        // if(previousDirection.sqrMagnitude < 0.01f)
        //     return false;

        // if(currentDirection.sqrMagnitude < 0.01f)
        //     return false;

        float angle =
            Vector3.Angle(
                previousDirection,
                currentDirection
            );

        return angle >= threshold;
    }
}