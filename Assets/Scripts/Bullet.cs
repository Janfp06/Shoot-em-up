using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] float speed = 14f;
    [SerializeField] float lifetime = 3f;
    [SerializeField] int damage = 1;
    [SerializeField] GameObject hitEffect;

    bool hit;

    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = transform.right * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hit) return;

        if (other.CompareTag("Enemy"))
        {
            var health = other.GetComponentInParent<Health>();
            if (health != null) health.TakeDamage(damage);
            Impact();
        }
        else if (other.CompareTag("Obstacle"))
        {
            Impact();
        }
    }

    void Impact()
    {
        hit = true;
        if (hitEffect != null) Instantiate(hitEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public int Damage => damage;
}
