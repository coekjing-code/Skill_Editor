using UnityEngine;

public class MoveIntentResolver : MonoBehaviour
{
    [SerializeField]
    private float tapThreshold = 0.12f;

    private bool holding;

    private float holdStartTime;

    public bool IsTap { get; private set; }

    public bool IsHold { get; private set; }

    public void Tick(Vector2 input)
    {
        // 判断当前是轻点还是长按
        if(input.sqrMagnitude > 0.1f)
        {
            if(!holding)
            {
                holding = true;

                holdStartTime = Time.time;
            }

            float holdTime = Time.time - holdStartTime;
            IsTap = holdTime < tapThreshold;
            IsHold = holdTime >= tapThreshold;
        }
        else
        {
            holding = false;
            IsTap = false;
            IsHold = false;
        }
    }
}