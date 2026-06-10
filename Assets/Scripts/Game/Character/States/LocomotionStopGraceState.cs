using UnityEngine;

public class LocomotionStopGraceState
    : CharacterState
{
    private readonly bool wasRunning;

    private readonly Vector3 previousDirection;

    private float timer;

    private const float GraceDuration = 0.12f;

    public LocomotionStopGraceState(
        CharacterBrain brain,
        bool wasRunning,
        Vector3 previousDirection
    ) : base(brain)
    {
        this.wasRunning = wasRunning;

        this.previousDirection =
            previousDirection;
    }

    public override void Enter()
    {
        timer = GraceDuration;
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;

        Vector2 move =
            brain.Input.MoveInput;

        if(move.sqrMagnitude > 0.01f)
        {
            HandleMovementReturn();

            return;
        }
        // 如果0.12秒内没有按键输入，进入Idle状态
        if(timer <= 0f)
        {
            brain.StateMachine.ChangeState(
                new IdleState(brain)
            );
        }
    }

    private void HandleMovementReturn()
    {
        Vector3 currentDirection =
            brain.Motor.CalculateMoveDirection();

        float angle =
            Vector3.Angle(
                previousDirection,
                currentDirection
            );

        if(angle >= 135f)
        {
            brain.StateMachine.ChangeState(
                new TurnBackState(
                    brain,
                    wasRunning
                    ? "RunTurn180"
                    : "WalkTurn180"
                )
            );

            return;
        }

        brain.StateMachine.ChangeState(
            wasRunning
            ? new RunState(brain)
            : new MoveState(brain)
        );
    }
}