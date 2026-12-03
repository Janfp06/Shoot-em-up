using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthHearts : MonoBehaviour
{
    [SerializeField] Health target;
    [SerializeField] Image heartPrefab;
    [SerializeField] Sprite fullHeart;
    [SerializeField] Sprite emptyHeart;
    [SerializeField] Color emptyColor = new Color(1f, 1f, 1f, 0.2f);

    [Header("Temblor al perder vida")]
    [SerializeField] float shakeDuration = 0.35f;
    [SerializeField] float shakeAmount = 8f;
    [SerializeField] float punchScale = 1.5f;

    Image[] hearts;
    RectTransform rect;
    Vector2 basePos;
    int previous;
    Coroutine shaking;

    void Start()
    {
        rect = (RectTransform)transform;
        basePos = rect.anchoredPosition;

        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.GetComponent<Health>();
        }
        if (target == null) return;

        hearts = new Image[target.Max];
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i] = Instantiate(heartPrefab, transform);
        }

        previous = target.Current;
        target.Changed += Refresh;
        Refresh(target);
    }

    void OnDestroy()
    {
        if (target != null) target.Changed -= Refresh;
    }

    void Refresh(Health health)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            bool full = i < health.Current;
            if (emptyHeart != null)
            {
                hearts[i].sprite = full ? fullHeart : emptyHeart;
                hearts[i].color = Color.white;
            }
            else
            {
                hearts[i].sprite = fullHeart;
                hearts[i].color = full ? Color.white : emptyColor;
            }
        }

        if (health.Current < previous)
        {
            if (shaking != null) StopCoroutine(shaking);
            ResetShake();
            shaking = StartCoroutine(Shake(Mathf.Max(health.Current, 0), previous));
        }
        previous = health.Current;
    }

    IEnumerator Shake(int firstLost, int lastLostExclusive)
    {
        float t = 0f;
        while (t < shakeDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = 1f - Mathf.Clamp01(t / shakeDuration);
            rect.anchoredPosition = basePos + Random.insideUnitCircle * shakeAmount * k;

            for (int i = firstLost; i < lastLostExclusive && i < hearts.Length; i++)
            {
                hearts[i].rectTransform.localScale = Vector3.one * (1f + (punchScale - 1f) * k);
            }
            yield return null;
        }
        ResetShake();
        shaking = null;
    }

    void ResetShake()
    {
        rect.anchoredPosition = basePos;
        foreach (var heart in hearts) heart.rectTransform.localScale = Vector3.one;
    }
}
