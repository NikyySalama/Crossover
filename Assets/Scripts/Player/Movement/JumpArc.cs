using UnityEngine;

public static class JumpArc
{
    public static float Evaluate(float progress, float height)
    {
        return Mathf.Sin(progress * Mathf.PI) * height;
    }
}
