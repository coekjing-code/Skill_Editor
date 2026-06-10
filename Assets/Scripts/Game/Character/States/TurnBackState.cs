using UnityEngine;

public class TurnBackState : CharacterState
{
    private readonly string animName;

    public TurnBackState(
        CharacterBrain brain,
        string animName
    ) : base(brain)
    {
        this.animName = animName;
    }

    public override void Enter()
    {
        brain.Motor.UseRootMotionPosition = true;

        brain.Motor.UseRootMotionRotation = true;

        brain.Animator.PlayAction(
            animName
        );

    }

    public override void Tick()
    {
        var anim = brain.GetComponent<Animator>();

        if(!anim.IsInTransition(0) && anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.95f)
        {
            brain.StateMachine.ChangeState(
                brain.Input.RunHeld ? new RunState(brain) : new MoveState(brain)
            );
        }
    }

    public override void Exit()
    {
        brain.Motor.UseRootMotionPosition = false;

        brain.Motor.UseRootMotionRotation = false;
    }
}