using System.Collections;
using UnityEngine;

public class EnemyWasp : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] SpriteRenderer body;
    [SerializeField] Sprite spriteMove;
    [SerializeField] Sprite spriteAttack;
    [SerializeField] Transform visual;

    [Header("Alas por pose")]
    [SerializeField] Transform wings;
    [SerializeField] Vector2 wingsPosMove;
    [SerializeField] float wingsAngleMove;
    [SerializeField] Vector2 wingsPosAttack;
    [SerializeField] float wingsAngleAttack;

    [Header("Entrada")]
    [SerializeField] float enterSpeed = 6f;
    [SerializeField] float stopDistanceFromRight = 3f;

    [Header("Aviso")]
    [SerializeField] float telegraphTime = 0.9f;
    [SerializeField] float lockAimBefore = 0.25f;
    [SerializeField] float shakeAmount = 0.06f;
    [SerializeField] float aimAngleOffset = 0f;
    [SerializeField] float maxAimAngle = 60f;

    [Header("Picado")]
    [SerializeField] float diveSpeed = 12f;

    Camera cam;
    Transform player;
    Collider2D playerCollider;
    AimPoint aimPoint;
    Vector2 diveDirection = Vector2.left;

    IEnumerator Start()
    {
        cam = Camera.main;
        aimPoint = FindFirstObjectByType<AimPoint>();
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerCollider = playerObj.GetComponentInChildren<Collider2D>();
        }

        SetPose(false);

        float stopX = RightEdge() - stopDistanceFromRight;
        while (transform.position.x > stopX)
        {
            transform.position += Vector3.left * enterSpeed * Time.deltaTime;
            yield return null;
        }

        SetPose(true);
        float t = 0f;
        while (t < telegraphTime)
        {
            t += Time.deltaTime;
            Debug.DrawLine(transform.position, TargetPoint(), Color.red);
            if ((player != null || aimPoint != null) && t < telegraphTime - lockAimBefore)
            {
                diveDirection = ClampToCone((TargetPoint() - (Vector2)transform.position).normalized);
                AimAt(diveDirection);
            }
            SetPose(true);
            visual.localPosition = Random.insideUnitCircle * shakeAmount;
            yield return null;
        }
        visual.localPosition = Vector3.zero;

        while (!IsFarOffscreen())
        {
            transform.position += (Vector3)(diveDirection * diveSpeed * Time.deltaTime);
            yield return null;
        }
        Destroy(gameObject);
    }

    Vector2 ClampToCone(Vector2 dir)
    {
        float angle = Vector2.SignedAngle(Vector2.left, dir);
        angle = Mathf.Clamp(angle, -maxAimAngle, maxAimAngle);
        return Quaternion.Euler(0f, 0f, angle) * Vector2.left;
    }

    void SetPose(bool attack)
    {
        body.sprite = attack ? spriteAttack : spriteMove;
        if (wings == null) return;
        wings.localPosition = attack ? wingsPosAttack : wingsPosMove;
        wings.localRotation = Quaternion.Euler(0f, 0f, attack ? wingsAngleAttack : wingsAngleMove);
    }

    Vector2 TargetPoint()
    {
        if (aimPoint != null) return aimPoint.transform.position;
        if (playerCollider != null) return playerCollider.bounds.center;
        return player != null ? (Vector2)player.position : (Vector2)transform.position;
    }

    void AimAt(Vector2 dir)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + 180f + aimAngleOffset);
    }

    float RightEdge()
    {
        return cam.transform.position.x + cam.orthographicSize * cam.aspect;
    }

    bool IsFarOffscreen()
    {
        Vector3 c = cam.transform.position;
        float halfW = cam.orthographicSize * cam.aspect;
        Vector3 p = transform.position;
        return p.x < c.x - halfW - 4f || p.x > c.x + halfW + 4f
            || p.y < c.y - cam.orthographicSize - 4f || p.y > c.y + cam.orthographicSize + 4f;
    }
}
