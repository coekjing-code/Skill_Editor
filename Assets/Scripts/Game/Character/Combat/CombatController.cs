using UnityEngine;

public class CombatController : MonoBehaviour
{
    private CharacterBrain brain;
    private CombatAction currentAction;

    private void Awake()
    {
        brain = GetComponent<CharacterBrain>();
    }

    public void Tick()
    {
        currentAction?.Tick();
    }

    public void TryStartAction(CombatAction action)
    {
        if(currentAction != null) return;

        if(!action.CanStart()) return;

        currentAction = action;
        currentAction.Start();
    }

    public void StopCurrentAction()
    {
        currentAction?.Stop();
        currentAction = null;
    }
}