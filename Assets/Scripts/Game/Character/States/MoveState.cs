using UnityEngine;

public class MoveState : CharacterState
{
    private MovementHistory history;

    public MoveState(CharacterBrain brain)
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

        HandleRun();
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

        // 无论是立马按下反方向键还是松开按键，都进入等待状态
        if (brain.Input.MoveInput.sqrMagnitude < 0.01f || TurnBackResolver.ShouldTurnBack(history.LastMoveDirection, currentDirection))
        {
            brain.StateMachine.ChangeState(
                new LocomotionStopGraceState(
                    brain,
                    false,
                    history.LastMoveDirection
                )
            );

            return;
        }

        brain.Motor.Move(
            brain.Motor.walkSpeed
        );

        brain.Animator.SetVelocity(0.5f);
    }

    private void HandleRun()
    {
        if(brain.Input.RunHeld)
        {
            brain.StateMachine.ChangeState(
                new RunState(brain)
            );
        }
    }
}