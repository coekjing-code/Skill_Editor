using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public float damage = 10f;
    public float activeTime = 0.2f;

    private bool isActive = false;
    private Collider hitCollider;

    private void Awake()
    {
        hitCollider = GetComponent<Collider>();
        hitCollider.enabled = false;
    }

    public void Activate()
    {
        isActive = true;
        hitCollider.enabled = true;
        Invoke(nameof(Deactivate), activeTime);
    }

    private void Deactivate()
    {
        isActive = false;
        hitCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;

        Hurtbox hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox != null)
        {
            hurtbox.TakeDamage(damage);
        }
    }
}