using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    public float health = 100f;

    public void TakeDamage(float damage)
    {
        health -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage, remaining {health}");

        if (health <= 0)
        {
            Debug.Log($"{gameObject.name} died.");
            // TODO: 死亡逻辑
        }
    }
}