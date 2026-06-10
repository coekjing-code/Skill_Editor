using UnityEngine;

public class MovementHistory : MonoBehaviour
{
    public Vector2 CurrentInput { get; private set; }

    public Vector2 LastNonZeroInput { get; private set; }

    public float LastMoveTime { get; private set; }

    public Vector3 LastMoveDirection { get; private set; }

    [SerializeField]
    private float moveGraceTime = 0.12f;

    public bool HasMoveIntent =>
        Time.time - LastMoveTime <= moveGraceTime;

    public void UpdateInput(Vector2 input,Vector3 worldDir)
    {
        CurrentInput = input;

        if(input.sqrMagnitude > 0.01f)
        {
            LastNonZeroInput = input;

            LastMoveDirection = worldDir;

            LastMoveTime = Time.time;
        }
    }
}