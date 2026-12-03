using UnityEngine;

public class EnemyMosquito : MonoBehaviour
{
    [SerializeField] float speed = 4f;
    [SerializeField] float amplitude = 1.5f;
    [SerializeField] float frequency = 2f;
    [SerializeField] float phase;

    Camera cam;
    float startY;
    float spawnTime;

    void Start()
    {
        cam = Camera.main;
        startY = transform.position.y;
        spawnTime = Time.time;
    }

    void Update()
    {
        float t = Time.time - spawnTime;
        Vector3 p = transform.position;
        p.x -= speed * Time.deltaTime;
        p.y = startY + Mathf.Sin(t * frequency + phase) * amplitude;
        transform.position = p;

        float leftEdge = cam.transform.position.x - cam.orthographicSize * cam.aspect;
        if (p.x < leftEdge - 3f) Destroy(gameObject);
    }
}
