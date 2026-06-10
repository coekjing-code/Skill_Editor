public abstract class CharacterState
{
    protected CharacterBrain brain;

    protected CharacterState(CharacterBrain brain)
    {
        this.brain = brain;
    }

    public virtual void Enter(){}
    public virtual void Tick(){}
    public virtual void Exit(){}
}