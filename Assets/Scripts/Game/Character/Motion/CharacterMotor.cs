using UnityEngine;

public class CharacterMotor : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private CharacterController controller;

    [SerializeField]
    private Transform cameraTransform;

    [SerializeField]
    private GroundChecker groundChecker;

    private CharacterBrain brain;

    [Header("Movement")]
    public float walkSpeed = 2f;

    public float runSpeed = 5f;

    public float rotationSpeed = 12f;

    [Header("Jump")]
    public float jumpHeight = 1.2f;

    [Header("Gravity")]
    public float gravity = -25f;

    private Vector3 velocity;

    private PlayerInputHandler input;

    public bool IsGrounded =>
        groundChecker.IsGrounded();

    public bool UseRootMotionPosition { get; set; }

    public bool UseRootMotionRotation { get; set; }

    private void Awake()
    {
        input =
            GetComponent<PlayerInputHandler>();

        brain =
            GetComponent<CharacterBrain>();
    }

    public void Tick()
    {
        ApplyGravity();
    }

    public Vector3 CalculateMoveDirection()
    {
        Vector2 moveInput =
            input.MoveInput;

        Vector3 forward =
            cameraTransform.forward;

        Vector3 right =
            cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDir =
            forward * moveInput.y +
            right * moveInput.x;

        return moveDir.normalized;
    }

    public void Move(float speed)
    {
        if(brain.IsLocking)
        {
            MoveStrafe(speed);
            return;
        }

        Vector3 dir =
            CalculateMoveDirection();

        controller.Move(
            dir * speed * Time.deltaTime
        );

        RotateTo(dir);
    }

    private void MoveStrafe(float speed)
    {
        Vector3 dir =
            CalculateMoveDirection();

        controller.Move(
            dir * speed * Time.deltaTime
        );

        Transform target =
            brain.TargetSelector.CurrentTarget;

        if(target == null)
            return;

        Vector3 lookDir =
            target.position - transform.position;

        lookDir.y = 0;

        RotateTo(lookDir.normalized);
    }

    public void RotateTo(Vector3 dir)
    {
        if(dir.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRot =
            Quaternion.LookRotation(dir);

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.deltaTime
            );
    }

    public float AngleToDirection(Vector3 dir)
    {
        return Vector3.Angle(
            transform.forward,
            dir
        );
    }

    public void Jump()
    {
        velocity.y =
            Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
    }

    public void ApplyRootMotion(
        Vector3 deltaPosition,
        Quaternion deltaRotation
    )
    {
        if(UseRootMotionPosition)
        {
            controller.Move(deltaPosition);
        }

        if(UseRootMotionRotation)
        {
            transform.rotation *= deltaRotation;
        }
    }

    private void ApplyGravity()
    {
        if(IsGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y +=
            gravity * Time.deltaTime;

        controller.Move(
            velocity * Time.deltaTime
        );
    }
}