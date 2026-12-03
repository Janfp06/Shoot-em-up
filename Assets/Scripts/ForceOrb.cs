using UnityEngine;

// Orbe bioluminiscente (el "force"). Hijo del Player: lo sigue con un pequeño retraso,
// flota suavemente y dispara solo.
public class ForceOrb : MonoBehaviour
{
    [Header("Seguimiento")]
    [SerializeField] Transform player;
    [SerializeField] Vector2 offset = new Vector2(1.2f, 0f);
    [SerializeField] float followSmooth = 10f;

    [Header("Flotar")]
    [SerializeField] float bobAmount = 0.12f;
    [SerializeField] float bobSpeed = 3f;
    [SerializeField] float pulseAmount = 0.08f;

    [Header("Disparo")]
    [SerializeField] Bullet bulletPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float startDelay = 3f;
    [SerializeField] float minInterval = 0.8f;
    [SerializeField] float maxInterval = 2.5f;

    float nextShot;
    Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
        nextShot = Time.time + startDelay;
        if (player == null && transform.parent != null) player = transform.parent;

        // Se desacopla del padre para poder seguirlo con retraso (efecto "elástico").
        transform.SetParent(null);
        if (player != null) transform.position = player.position + (Vector3)offset;
    }

    void Update()
    {
        if (player == null)
        {
            Destroy(gameObject);
            return;
        }

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        Vector3 target = player.position + (Vector3)offset + Vector3.up * bob;
        transform.position = Vector3.Lerp(transform.position, target, 1f - Mathf.Exp(-followSmooth * Time.deltaTime));

        float pulse = 1f + Mathf.Sin(Time.time * bobSpeed * 2f) * pulseAmount;
        transform.localScale = baseScale * pulse;

        if (bulletPrefab != null && Time.time >= nextShot)
        {
            nextShot = Time.time + Random.Range(minInterval, maxInterval);
            Transform p = firePoint != null ? firePoint : transform;
            Instantiate(bulletPrefab, p.position, Quaternion.identity);
            Sfx.Play(SfxType.OrbShoot, 0.4f);
        }
    }
}
