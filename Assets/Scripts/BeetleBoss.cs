using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class BeetleBoss : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform visual;
    [SerializeField] Transform bodyPivot;
    [SerializeField] Transform[] legsA;
    [SerializeField] Transform[] legsB;
    [SerializeField] Transform ballSpawn;
    [SerializeField] DungBall dungBallPrefab;
    [SerializeField] GameObject landEffect;

    [Header("Movimiento")]
    [SerializeField] float walkSpeed = 2.5f;
    [SerializeField] float chargeSpeed = 10f;
    [SerializeField] float edgeMargin = 2.5f;
    [SerializeField] float walkTimeMin = 2f;
    [SerializeField] float walkTimeMax = 3f;

    [Header("Patas")]
    [SerializeField] float gaitSpeed = 8f;
    [SerializeField] float walkLegAngle = 20f;
    [SerializeField] float bobHeight = 0.05f;

    [Header("Embestida")]
    [SerializeField] float chargeTelegraph = 0.8f;
    [SerializeField] float chargeTilt = -8f;

    [Header("Salto")]
    [SerializeField] float jumpTelegraph = 0.6f;
    [SerializeField] float jumpTime = 1.1f;
    [SerializeField] float jumpHeight = 4.5f;
    [SerializeField] float crouchScaleY = 0.85f;

    [Header("Bola de restos")]
    [SerializeField] float throwTelegraph = 0.7f;
    [SerializeField] float throwTilt = -25f;
    [SerializeField] float ballFlightTime = 1.2f;
    [SerializeField] float ballSpread = 1.5f;

    [Header("Aturdido")]
    [SerializeField] float stunTime = 2f;
    [SerializeField] float stunTilt = 12f;
    [SerializeField] float stunLegSpread = 25f;
    [SerializeField] float stunDamageMultiplier = 2f;

    [Header("Fase 2 (mitad de vida)")]
    [SerializeField] float enragedSpeedFactor = 1.3f;
    [SerializeField] float enragedTelegraphFactor = 0.6f;

    [SerializeField] float shakeAmount = 0.05f;

    Camera cam;
    Health health;
    Transform player;
    AimPoint aimPoint;

    Vector3 baseBodyPos;
    float groundY;
    int facing = -1;
    bool enraged;

    float legPhase;
    float legAmp, legAmpTarget;
    float legOffA, legOffATarget;
    float legOffB, legOffBTarget;
    float gaitMul = 1f;

    float WalkSpeed => enraged ? walkSpeed * enragedSpeedFactor : walkSpeed;

    IEnumerator Start()
    {
        cam = Camera.main;
        health = GetComponent<Health>();
        health.Changed += OnHealthChanged;

        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
        aimPoint = FindFirstObjectByType<AimPoint>();

        baseBodyPos = bodyPivot.localPosition;
        groundY = transform.position.y;
        SetFacing(-1);

        yield return Enter();

        int last = Random.Range(0, 3);
        while (true)
        {
            yield return Walk(Random.Range(walkTimeMin, walkTimeMax));

            int attacks = enraged ? 2 : 1;
            for (int i = 0; i < attacks; i++)
            {
                last = (last + Random.Range(1, 3)) % 3;
                switch (last)
                {
                    case 0: yield return Charge(); break;
                    case 1: yield return Jump(); break;
                    default: yield return Throw(); break;
                }
            }

            yield return Stun();
        }
    }

    void OnDestroy()
    {
        if (health != null) health.Changed -= OnHealthChanged;
    }

    void OnHealthChanged(Health h)
    {
        if (!enraged && h.Current <= h.Max / 2) enraged = true;
    }

    // ---------- Patas y balanceo ----------

    void Update()
    {
        legAmp = Mathf.MoveTowards(legAmp, legAmpTarget, 120f * Time.deltaTime);
        legOffA = Mathf.MoveTowards(legOffA, legOffATarget, 200f * Time.deltaTime);
        legOffB = Mathf.MoveTowards(legOffB, legOffBTarget, 200f * Time.deltaTime);
        legPhase += Time.deltaTime * gaitSpeed * gaitMul;

        float s = Mathf.Sin(legPhase) * legAmp;
        foreach (var leg in legsA) leg.localRotation = Quaternion.Euler(0f, 0f, s + legOffA);
        foreach (var leg in legsB) leg.localRotation = Quaternion.Euler(0f, 0f, -s + legOffB);

        if (legAmp > 0.01f && walkLegAngle > 0f)
        {
            float bob = Mathf.Abs(Mathf.Sin(legPhase)) * bobHeight * (legAmp / walkLegAngle);
            bodyPivot.localPosition = baseBodyPos + Vector3.up * bob;
        }
    }

    void SetLegs(float amp, float mul = 1f, float offA = 0f, float offB = 0f)
    {
        legAmpTarget = amp;
        gaitMul = mul;
        legOffATarget = offA;
        legOffBTarget = offB;
    }

    // ---------- Estados ----------

    IEnumerator Enter()
    {
        SetLegs(walkLegAngle, 1.5f);
        GetBounds(out _, out float max);
        while (transform.position.x > max)
        {
            SetX(transform.position.x - WalkSpeed * 1.5f * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator Walk(float duration)
    {
        SetLegs(walkLegAngle);
        float end = Time.time + duration;
        while (Time.time < end)
        {
            GetBounds(out float min, out float max);
            float x = transform.position.x + facing * WalkSpeed * Time.deltaTime;
            if (x <= min) { x = min; SetFacing(1); }
            else if (x >= max) { x = max; SetFacing(-1); }
            SetX(x);
            yield return null;
        }
    }

    IEnumerator Charge()
    {
        FacePlayer();
        yield return Telegraph(chargeTilt, T(chargeTelegraph));

        SetLegs(walkLegAngle, 2.5f);
        GetBounds(out float min, out float max);
        while (true)
        {
            float x = transform.position.x + facing * chargeSpeed * Time.deltaTime;
            bool atEdge = (facing < 0 && x <= min) || (facing > 0 && x >= max);
            SetX(Mathf.Clamp(x, min, max));
            if (atEdge) break;
            yield return null;
        }
        ResetPose();
    }

    IEnumerator Jump()
    {
        FacePlayer();
        SetLegs(0f);

        float crouch = T(jumpTelegraph);
        float t = 0f;
        while (t < crouch)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / crouch);
            bodyPivot.localScale = new Vector3(1f, Mathf.Lerp(1f, crouchScaleY, k), 1f);
            bodyPivot.localPosition = baseBodyPos + (Vector3)(Random.insideUnitCircle * shakeAmount);
            yield return null;
        }
        ResetPose();

        GetBounds(out float min, out float max);
        float startX = transform.position.x;
        float targetX = Mathf.Clamp(PlayerPos().x, min, max);

        for (float u = 0f; u < 1f; u += Time.deltaTime / jumpTime)
        {
            float x = Mathf.Lerp(startX, targetX, u);
            float y = groundY + jumpHeight * 4f * u * (1f - u);
            transform.position = new Vector3(x, y, transform.position.z);
            yield return null;
        }
        transform.position = new Vector3(targetX, groundY, transform.position.z);

        Sfx.Play(SfxType.BossLand, 0.3f);
        if (landEffect != null) Instantiate(landEffect, transform.position, Quaternion.identity);
    }

    IEnumerator Throw()
    {
        FacePlayer();
        yield return Telegraph(throwTilt, T(throwTelegraph));

        int count = enraged ? 3 : 1;
        for (int i = 0; i < count; i++)
        {
            float offset = (i - (count - 1) / 2f) * ballSpread;
            LaunchBall(offset);
            yield return new WaitForSeconds(0.25f);
        }
        ResetPose();
    }

    IEnumerator Stun()
    {
        health.DamageMultiplier = stunDamageMultiplier;
        SetLegs(0f, 1f, stunLegSpread, -stunLegSpread);
        bodyPivot.localRotation = Quaternion.Euler(0f, 0f, stunTilt);

        float time = enraged ? stunTime * 0.8f : stunTime;
        float end = Time.time + time;
        while (Time.time < end)
        {
            bodyPivot.localPosition = baseBodyPos + (Vector3)(Random.insideUnitCircle * shakeAmount * 0.5f);
            yield return null;
        }

        health.DamageMultiplier = 1f;
        ResetPose();
    }

    // ---------- Ayudas ----------

    IEnumerator Telegraph(float angle, float time)
    {
        SetLegs(0f);
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / time);
            bodyPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, angle, k));
            bodyPivot.localPosition = baseBodyPos + (Vector3)(Random.insideUnitCircle * shakeAmount);
            yield return null;
        }
        bodyPivot.localPosition = baseBodyPos;
    }

    void LaunchBall(float xOffset)
    {
        var ball = Instantiate(dungBallPrefab, ballSpawn.position, Quaternion.identity);
        Vector2 target = PlayerPos() + Vector2.right * xOffset;
        ball.Launch(target, ballFlightTime);
        Sfx.Play(SfxType.Throw, 0.1f);
    }

    float T(float seconds)
    {
        return enraged ? seconds * enragedTelegraphFactor : seconds;
    }

    void ResetPose()
    {
        bodyPivot.localRotation = Quaternion.identity;
        bodyPivot.localScale = Vector3.one;
        bodyPivot.localPosition = baseBodyPos;
    }

    void SetFacing(int dir)
    {
        facing = dir;
        visual.localScale = new Vector3(dir, 1f, 1f);
    }

    void FacePlayer()
    {
        SetFacing(PlayerPos().x >= transform.position.x ? 1 : -1);
    }

    Vector2 PlayerPos()
    {
        if (aimPoint != null) return aimPoint.transform.position;
        if (player != null) return player.position;
        return transform.position;
    }

    void GetBounds(out float min, out float max)
    {
        float half = cam.orthographicSize * cam.aspect;
        min = cam.transform.position.x - half + edgeMargin;
        max = cam.transform.position.x + half - edgeMargin;
    }

    void SetX(float x)
    {
        Vector3 p = transform.position;
        p.x = x;
        transform.position = p;
    }
}
