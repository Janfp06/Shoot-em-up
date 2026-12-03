using System.Collections.Generic;
using UnityEngine;

public class ForegroundSpawner : MonoBehaviour
{
    class Item
    {
        public Transform t;
        public float speed;
        public float halfWidth;
    }

    [SerializeField] Sprite[] sprites;
    [SerializeField] string sortingLayer = "Foreground";
    [SerializeField] int orderInLayer = 0;
    [SerializeField] Color tint = new Color(0.1f, 0.1f, 0.14f, 1f);

    [Header("Aparicion")]
    [SerializeField] float minInterval = 1.5f;
    [SerializeField] float maxInterval = 5f;

    [Header("Movimiento")]
    [SerializeField] float minSpeed = 4f;
    [SerializeField] float maxSpeed = 7f;

    [Header("Variacion")]
    [SerializeField] float minScale = 0.8f;
    [SerializeField] float maxScale = 1.6f;
    [SerializeField] float baseY = -5f;
    [SerializeField] float yJitter = 1f;
    [SerializeField] bool randomFlip = true;

    readonly List<Item> items = new List<Item>();
    Camera cam;
    float nextSpawn;

    void Start()
    {
        cam = Camera.main;
        nextSpawn = Time.time + Random.Range(minInterval, maxInterval);
    }

    void Update()
    {
        float camX = cam.transform.position.x;
        float halfW = cam.orthographicSize * cam.aspect;

        // Con el nivel casi parado no salen árboles nuevos; los que hay terminan de pasar.
        bool canSpawn = ScrollControl.Factor > 0.5f;
        if (canSpawn && Time.time >= nextSpawn && sprites.Length > 0)
        {
            nextSpawn = Time.time + Random.Range(minInterval, maxInterval);
            Spawn(camX + halfW);
        }

        for (int i = items.Count - 1; i >= 0; i--)
        {
            Item it = items[i];
            it.t.position += Vector3.left * it.speed * Time.deltaTime;
            if (it.t.position.x + it.halfWidth < camX - halfW)
            {
                Destroy(it.t.gameObject);
                items.RemoveAt(i);
            }
        }
    }

    void Spawn(float rightEdge)
    {
        Sprite sprite = sprites[Random.Range(0, sprites.Length)];
        float scale = Random.Range(minScale, maxScale);
        float halfWidth = sprite.bounds.extents.x * scale;

        var go = new GameObject("FgTree");
        go.transform.SetParent(transform);
        go.transform.position = new Vector3(rightEdge + halfWidth, baseY + Random.Range(-yJitter, yJitter), 0f);
        go.transform.localScale = new Vector3(scale, scale, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerName = sortingLayer;
        sr.sortingOrder = orderInLayer;
        sr.color = tint;
        sr.flipX = randomFlip && Random.value > 0.5f;

        items.Add(new Item { t = go.transform, speed = Random.Range(minSpeed, maxSpeed), halfWidth = halfWidth });
    }
}
