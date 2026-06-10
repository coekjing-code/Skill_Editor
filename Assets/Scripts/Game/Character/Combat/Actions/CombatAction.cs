using UnityEngine;

public abstract class CombatAction
{
    protected CharacterBrain brain;

    protected CombatAction(CharacterBrain brain)
    {
        this.brain = brain;
    }

    public virtual bool CanStart()
    {
        return true;
    }

    public virtual void Start()
    {
    }

    public virtual void Tick()
    {
    }

    public virtual void Stop()
    {
    }
}