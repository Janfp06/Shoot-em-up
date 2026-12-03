using UnityEngine;

public class DungBall : MonoBehaviour
{
    [SerializeField] float gravity = -12f;
    [SerializeField] int damage = 1;
    [SerializeField] float lifetime = 5f;
    [SerializeField] float spinSpeed = 360f;
    [SerializeField] GameObject hitEffect;

    Vector2 velocity;
    bool launched;
    bool hit;

    // Calcula la velocidad inicial para que la bola llegue a "target" en "flightTime" segundos.
    public void Launch(Vector2 target, float flightTime)
    {
        Vector2 d = target - (Vector2)transform.position;
        velocity = new Vector2(
            d.x / flightTime,
            (d.y - 0.5f * gravity * flightTime * flightTime) / flightTime);
        launched = true;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (!launched) return;

        velocity.y += gravity * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hit) return;

        if (other.CompareTag("Player"))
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
}
