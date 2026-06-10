using UnityEngine;

public class RunState : CharacterState
{
    private MovementHistory history;

    public RunState(CharacterBrain brain)
        : base(brain)
    {
        history =
            brain.Input.MovementHistory;
    }

    public override void Enter()
    {
        brain.Animator.PlayLocomotion();
    }

    public override void Tick()
    {
        HandleJump();

        HandleMovement();

        HandleWalkFallback();
    }

    private void HandleJump()
    {
        if(
            brain.Input.InputBuffer
                .ConsumeInput(
                    BufferedInputType.Jump
                )
        )
        {
            brain.StateMachine.ChangeState(
                new JumpState(brain)
            );
        }
    }

    private void HandleMovement()
    {
        Vector3 currentDirection = brain.Motor.CalculateMoveDirection();

        if(brain.Input.MoveInput.sqrMagnitude < 0.01f || TurnBackResolver.ShouldTurnBack(history.LastMoveDirection, currentDirection))
        {
            brain.StateMachine.ChangeState(
                new LocomotionStopGraceState(
                    brain,
                    true,
                    history.LastMoveDirection
                )
            );

            return;
        }

        brain.Motor.Move(
            brain.Motor.runSpeed
        );

        brain.Animator.SetVelocity(1f);
    }

    private void HandleWalkFallback()
    {
        if(!brain.Input.RunHeld)
        {
            brain.StateMachine.ChangeState(
                new MoveState(brain)
            );
        }
    }
}