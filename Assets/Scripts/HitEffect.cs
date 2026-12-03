using UnityEngine;
using UnityEngine.Rendering.Universal;

public class HitEffect : MonoBehaviour
{
    [SerializeField] float lifetime = 0.25f;
    [SerializeField] float startScale = 0.5f;
    [SerializeField] float endScale = 1.5f;
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] Light2D glow;

    float elapsed;
    float glowStart;

    void Start()
    {
        if (glow != null) glowStart = glow.intensity;
        Apply(0f);
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        Apply(Mathf.Clamp01(elapsed / lifetime));
    }

    void Apply(float t)
    {
        transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, t);

        if (sprite != null)
        {
            var c = sprite.color;
            c.a = 1f - t;
            sprite.color = c;
        }

        if (glow != null) glow.intensity = glowStart * (1f - t);
    }
}
