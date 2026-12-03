using System;
using System.Collections;
using UnityEngine;

// Secuencia de muerte del jefe: se queda quieto, tiembla, explota por varios puntos,
// una explosión final y desaparece. En el prefab, Health > Destroy On Death DESACTIVADO.
[RequireComponent(typeof(Health))]
public class BossDeath : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] GameObject finalExplosionPrefab;
    [SerializeField] float duration = 3f;
    [SerializeField] float explosionInterval = 0.15f;
    [SerializeField] Vector2 explosionArea = new Vector2(2f, 1.2f);
    [SerializeField] float shakeAmount = 0.12f;
    [SerializeField] float fallSpeed = 15f;

    public event Action Finished;

    Health health;
    float groundY;
    bool running;

    void Awake()
    {
        health = GetComponent<Health>();
        health.Died += OnDied;
    }

    void Start()
    {
        groundY = transform.position.y;
    }

    void OnDestroy()
    {
        if (health != null) health.Died -= OnDied;
    }

    void OnDied(Health h)
    {
        if (running) return;
        running = true;
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        var boss = GetComponent<BeetleBoss>();
        if (boss != null)
        {
            boss.StopAllCoroutines();
            boss.enabled = false;
        }
        health.StopAllCoroutines();
        foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;

        var renderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (var r in renderers)
        {
            var col = r.color;
            col.a = 1f;
            r.color = col;
        }

        Vector3 basePos = visual != null ? visual.localPosition : Vector3.zero;
        float t = 0f;
        float nextExplosion = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;

            // Si murió en pleno salto, cae al suelo.
            Vector3 p = transform.position;
            p.y = Mathf.MoveTowards(p.y, groundY, fallSpeed * Time.deltaTime);
            transform.position = p;

            if (visual != null)
                visual.localPosition = basePos + (Vector3)(UnityEngine.Random.insideUnitCircle * shakeAmount);

            if (explosionPrefab != null && t >= nextExplosion)
            {
                nextExplosion = t + explosionInterval;
                Vector3 pos = transform.position + new Vector3(
                    UnityEngine.Random.Range(-explosionArea.x, explosionArea.x),
                    UnityEngine.Random.Range(0f, explosionArea.y * 2f), 0f);
                Instantiate(explosionPrefab, pos, Quaternion.identity);
            }
            yield return null;
        }

        if (finalExplosionPrefab != null)
            Instantiate(finalExplosionPrefab, transform.position + Vector3.up * explosionArea.y, Quaternion.identity);
        foreach (var r in renderers) r.enabled = false;

        Finished?.Invoke();
        Destroy(gameObject, 0.5f);
    }
}
