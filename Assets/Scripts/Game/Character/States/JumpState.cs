using UnityEngine;

public class JumpState : CharacterState
{
    public JumpState(CharacterBrain brain)
        : base(brain)
    {
    }

    public override void Enter()
    {
        brain.Motor.Jump();

        brain.Animator.PlayAction(
            "Jump"
        );
    }

    public override void Tick()
    {
        Vector2 move =
            brain.Input.MoveInput;

        if(move.sqrMagnitude > 0.1f)
        {
            brain.Motor.Move(
                brain.Motor.runSpeed
            );
        }

        if(brain.Motor.IsGrounded)
        {
            brain.StateMachine.ChangeState(
                new IdleState(brain)
            );
        }
    }
}