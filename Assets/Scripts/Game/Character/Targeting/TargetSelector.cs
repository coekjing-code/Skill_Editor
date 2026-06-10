using UnityEngine;

public class TargetSelector : MonoBehaviour
{
    [SerializeField]
    private float radius = 10f;

    [SerializeField]
    private LayerMask targetLayer;

    public Transform CurrentTarget { get; private set; }

    public bool HasTarget =>
        CurrentTarget != null;

    public void ToggleTarget()
    {
        if(CurrentTarget != null)
        {
            ClearTarget();
            return;
        }

        FindTarget();
    }

    private void FindTarget()
    {
        Collider[] hits =
            Physics.OverlapSphere(
                transform.position,
                radius,
                targetLayer
            );

        float closestDistance =
            Mathf.Infinity;

        Transform closest = null;

        foreach(Collider hit in hits)
        {
            float distance =
                Vector3.Distance(
                    transform.position,
                    hit.transform.position
                );

            if(distance < closestDistance)
            {
                closestDistance = distance;
                closest = hit.transform;
            }
        }

        CurrentTarget = closest;
    }

    public void ClearTarget()
    {
        CurrentTarget = null;
    }
}