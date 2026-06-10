using UnityEngine;

public class AttackAction : CombatAction
{
    private readonly string animationName;

    public AttackAction(
        CharacterBrain brain,
        string animationName
    ) : base(brain)
    {
        this.animationName = animationName;
    }
    public override bool CanStart()
    {
        CharacterAnimationTagController tags = brain.GetComponent<CharacterAnimationTagController>();

        return !tags.HasTag(AnimationTag.Attack);
    }

    public override void Start()
    {
        brain.Animator.PlayAction(animationName);

        // 启用 Root Motion Rotation
        brain.Motor.UseRootMotionRotation = true;

        // 同时触发 Hitbox
        var hitbox = brain.GetComponentInChildren<Hitbox>();
        if (hitbox != null)
        {
            hitbox.Activate();
        }
    }
}