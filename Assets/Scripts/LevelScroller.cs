using UnityEngine;

public class LevelScroller : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    [Tooltip("X a la que el nivel se para del todo (sala del jefe).")]
    [SerializeField] float endX = -100f;
    [Tooltip("Distancia antes de endX en la que frena poco a poco. 0 = parada en seco.")]
    [SerializeField] float brakeDistance = 8f;

    void Awake()
    {
        ScrollControl.Factor = 1f;
    }

    void Update()
    {
        float remaining = transform.position.x - endX;
        if (remaining <= 0f)
        {
            ScrollControl.Factor = 0f;
            return;
        }

        float f = brakeDistance > 0f ? Mathf.Clamp01(remaining / brakeDistance) : 1f;
        // Suaviza el final para que no frene de forma lineal.
        ScrollControl.Factor = f * f * (3f - 2f * f);

        float step = speed * ScrollControl.Factor * Time.deltaTime;
        transform.Translate(Vector3.left * Mathf.Min(step, remaining), Space.World);
    }
}
