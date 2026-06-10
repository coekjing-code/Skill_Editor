using UnityEngine;

public static class TurnBackDetector
{
    public static bool ShouldTurnBack(
        Vector3 previousDir,
        Vector3 currentDir,
        float threshold = 135f
    )
    {
        if(previousDir.sqrMagnitude < 0.01f)
            return false;

        if(currentDir.sqrMagnitude < 0.01f)
            return false;

        float angle =
            Vector3.Angle(
                previousDir,
                currentDir
            );

        return angle >= threshold;
    }
}