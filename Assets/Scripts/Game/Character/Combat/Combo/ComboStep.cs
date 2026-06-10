using UnityEngine;

[System.Serializable]
public class ComboStep
{
    public string animationName;
    public float cancelWindowStart = 0.3f;
    public float cancelWindowEnd = 0.7f;
    public float inputBufferTime = 0.2f;
}