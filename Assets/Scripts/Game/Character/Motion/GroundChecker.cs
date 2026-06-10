using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    [SerializeField]
    private Transform groundCheck;

    [SerializeField]
    private float radius = 0.2f;

    [SerializeField]
    private LayerMask groundLayer;

    public bool IsGrounded()
    {
        return Physics.CheckSphere(
            groundCheck.position,
            radius,
            groundLayer
        );
    }
}