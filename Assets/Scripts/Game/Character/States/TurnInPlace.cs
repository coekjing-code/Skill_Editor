using UnityEngine;

public class TurnInPlaceState : CharacterState
{
    private readonly string animName;

    public TurnInPlaceState(
        CharacterBrain brain,
        string animName
    ) : base(brain)
    {
        this.animName = animName;
    }

    public override void Enter()
    {
        brain.Motor.UseRootMotionRotation = true;

        brain.Animator.PlayAction(
            animName
        );
    }

    public override void Tick()
    {
        var anim = brain.GetComponent<Animator>();

        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);

        if(!anim.IsInTransition(0) && state.normalizedTime >= 0.95f)
        {
            brain.StateMachine.ChangeState(
                new IdleState(brain)
            );
        }
    }

    public override void Exit()
    {
        brain.Motor.UseRootMotionRotation = false;
    }
}