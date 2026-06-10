using System.Collections.Generic;
using UnityEngine;

public class InputBuffer : MonoBehaviour
{
    [SerializeField]
    private float bufferDuration = 0.2f;

    private readonly List<BufferedInputData> buffer = new();

    public void AddInput(BufferedInputType type)
    {
        buffer.Add(
            new BufferedInputData
            {
                Type = type,
                Time = Time.time
            }
        );
    }

    public bool ConsumeInput(BufferedInputType type)
    {
        Cleanup();

        for(int i = 0; i < buffer.Count; i++)
        {
            if(buffer[i].Type == type)
            {
                buffer.RemoveAt(i);

                return true;
            }
        }

        return false;
    }

    private void Cleanup()
    {
        float currentTime = Time.time;

        buffer.RemoveAll(
            x =>
                currentTime - x.Time >
                bufferDuration
        );
    }
}