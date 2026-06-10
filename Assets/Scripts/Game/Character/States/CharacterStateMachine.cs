public class CharacterStateMachine
{
    public CharacterState CurrentState { get; private set; }

    private CharacterBrain brain;

    public CharacterStateMachine(CharacterBrain brain)
    {
        this.brain = brain;
    }

    public void ChangeState(CharacterState newState)
    {
        CurrentState?.Exit();

        CurrentState = newState;

        CurrentState.Enter();
    }

    public void Tick()
    {
        CurrentState?.Tick();
    }
}