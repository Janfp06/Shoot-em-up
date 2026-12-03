using System;
using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 3;
    [SerializeField] float invulnerableTime = 0f;
    [SerializeField] bool destroyOnDeath = true;
    [SerializeField] GameObject deathEffect;
    [SerializeField] float blinkTime = 0.08f;
    [SerializeField, Range(0f, 1f)] float blinkAlpha = 0.35f;

    SpriteRenderer[] renderers;
    float invulnerableUntil;
    Coroutine blinking;

    public int Current { get; private set; }
    public bool IsDead { get; private set; }
    public int Max => maxHealth;
    public float DamageMultiplier { get; set; } = 1f;
    public event Action<Health> Changed;
    public event Action<Health> Died;

    void Awake()
    {
        Current = maxHealth;
        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || Time.time < invulnerableUntil) return;

        Current -= Mathf.Max(1, Mathf.RoundToInt(amount * DamageMultiplier));
        invulnerableUntil = Time.time + invulnerableTime;
        Changed?.Invoke(this);

        if (Current <= 0)
        {
            Die();
            return;
        }

        Sfx.Play(CompareTag("Player") ? SfxType.PlayerHurt : SfxType.Hit, CompareTag("Player") ? 0.15f : 0.15f);

        if (blinking != null) StopCoroutine(blinking);
        blinking = StartCoroutine(Blink(Mathf.Max(blinkTime, invulnerableTime)));
    }

    void Die()
    {
        IsDead = true;
        Sfx.Play(SfxType.Explosion, 0.05f);
        Died?.Invoke(this);
        if (deathEffect != null) Instantiate(deathEffect, transform.position, Quaternion.identity);
        if (destroyOnDeath) Destroy(gameObject);
    }

    IEnumerator Blink(float duration)
    {
        float end = Time.time + duration;
        bool low = true;
        while (Time.time < end)
        {
            SetAlpha(low ? blinkAlpha : 1f);
            low = !low;
            yield return new WaitForSeconds(blinkTime);
        }
        SetAlpha(1f);
        blinking = null;
    }

    void SetAlpha(float alpha)
    {
        foreach (var r in renderers)
        {
            var c = r.color;
            c.a = alpha;
            r.color = c;
        }
    }
}
