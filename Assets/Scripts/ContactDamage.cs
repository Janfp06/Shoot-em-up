using UnityEngine;

public class ContactDamage : MonoBehaviour
{
    [SerializeField] int damage = 1;

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var health = other.GetComponentInParent<Health>();
        if (health != null) health.TakeDamage(damage);
    }
}
