using UnityEngine;

public class IdleState : CharacterState
{
    private MoveIntentResolver resolver;

    public IdleState(CharacterBrain brain)
        : base(brain)
    {
        resolver =
            brain.Input.MoveIntentResolver;
    }

    public override void Enter()
    {
        brain.Animator.PlayLocomotion();

        brain.Animator.SetVelocity(0f);
    }

    public override void Tick()
    {
        HandleJump();

        HandleMovementIntent();

        brain.Animator.SetVelocity(0f);
    }

    private void HandleJump()
    {
        if (brain.Input.InputBuffer.ConsumeInput(BufferedInputType.Jump))
        {
            brain.StateMachine.ChangeState(
                new JumpState(brain)
            );
        }
    }

    private void HandleMovementIntent()
    {
        Vector2 move =
            brain.Input.MoveInput;

        if(move.sqrMagnitude < 0.01f)
            return;

        if(resolver.IsTap)
        {
            TryTurnInPlace();

            return;
        }

        if(resolver.IsHold)
        {
            brain.StateMachine.ChangeState(
                new StartMoveState(brain)
            );
        }
    }

    private void TryTurnInPlace()
    {
        Vector3 direction =
            brain.Motor.CalculateMoveDirection();

        float angle =
            brain.Motor.AngleToDirection(
                direction
            );

        if(angle < 40f)
            return;

        string animation =
            Vector3.Cross(
                brain.transform.forward,
                direction
            ).y > 0
            ? "TurnRight45"
            : "TurnLeft45";

        brain.StateMachine.ChangeState(
            new TurnInPlaceState(
                brain,
                animation
            )
        );
    }
}