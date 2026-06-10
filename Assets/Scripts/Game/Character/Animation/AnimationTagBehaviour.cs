using UnityEngine;

public class AnimationTagBehaviour
    : StateMachineBehaviour
{
    public AnimationTag Tag;

    public override void OnStateEnter(
        Animator animator,
        AnimatorStateInfo stateInfo,
        int layerIndex
    )
    {
        CharacterAnimationTagController tagController =
            animator.GetComponent<
                CharacterAnimationTagController>();

        if(tagController != null)
        {
            tagController.SetTag(Tag);
        }
    }

    public override void OnStateExit(
        Animator animator,
        AnimatorStateInfo stateInfo,
        int layerIndex
    )
    {
        CharacterAnimationTagController tagController =
            animator.GetComponent<
                CharacterAnimationTagController>();

        if(tagController != null)
        {
            tagController.ClearTag(Tag);
        }
    }
}