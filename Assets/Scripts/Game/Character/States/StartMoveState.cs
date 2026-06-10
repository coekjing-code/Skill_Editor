using UnityEngine;

public class StartMoveState : CharacterState
{
    public StartMoveState(CharacterBrain brain)
        : base(brain){}

    public override void Tick()
    {
        Vector3 moveDir =
            brain.Motor.CalculateMoveDirection();

        float angle =
            brain.Motor.AngleToDirection(moveDir);

        brain.Motor.RotateTo(moveDir);

        if(angle < 10f)
        {
            brain.StateMachine.ChangeState(
                new MoveState(brain)
            );
        }
    }
}