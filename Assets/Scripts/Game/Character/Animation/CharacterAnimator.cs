using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
    [SerializeField]
    public Animator animator;

    private CharacterMotor motor;

    private CharacterBrain brain;

    private static readonly int Velocity =
        Animator.StringToHash("Velocity");

    private static readonly int Grounded =
        Animator.StringToHash("Grounded");

    private static readonly int MoveX =
        Animator.StringToHash("MoveX");

    private static readonly int MoveZ =
        Animator.StringToHash("MoveZ");

    private static readonly int LockTarget =
        Animator.StringToHash("LockTarget");

    private void Awake()
    {
        motor =
            GetComponent<CharacterMotor>();

        brain =
            GetComponent<CharacterBrain>();
    }

    public void Tick()
    {
        animator.SetBool(
            Grounded,
            motor.IsGrounded
        );

        animator.SetBool(
            LockTarget,
            brain.IsLocking
        );

        Vector2 move =
            brain.Input.MoveInput;

        animator.SetFloat(
            MoveX,
            move.x,
            0.1f,
            Time.deltaTime
        );

        animator.SetFloat(
            MoveZ,
            move.y,
            0.1f,
            Time.deltaTime
        );
    }

    public void LateTick()
    {
    }

    public void PlayLocomotion()
    {
        if(brain.IsLocking)
        {
            animator.CrossFade(
                "LocomotionLock",
                0.15f
            );
        }
        else
        {
            animator.CrossFade(
                "LocomotionFree",
                0.15f
            );
        }
    }

    public void PlayAction(string stateName)
    {
        animator.CrossFade(
            stateName,
            0.1f
        );
    }

    public void SetVelocity(float value)
    {
        animator.SetFloat(
            Velocity,
            value,
            0.1f,
            Time.deltaTime
        );
    }

    private void OnAnimatorMove()
    {
        motor.ApplyRootMotion(
            animator.deltaPosition,
            animator.deltaRotation
        );
    }
}