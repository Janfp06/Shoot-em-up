using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] float speed = 1f;

    float tileWidth;
    float offset;
    Vector3 startPos;

    void Start()
    {
        var sr = GetComponent<SpriteRenderer>();
        tileWidth = sr.sprite.bounds.size.x * transform.localScale.x;
        startPos = transform.position;
    }

    void Update()
    {
        offset = Mathf.Repeat(offset + speed * ScrollControl.Factor * Time.deltaTime, tileWidth);
        transform.position = startPos + Vector3.left * offset;
    }
}
