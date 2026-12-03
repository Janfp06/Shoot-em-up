using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 6f;
    [SerializeField] float padding = 0.5f;

    Rigidbody2D rb;
    Vector2 input;
    Camera cam;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    void Update()
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        input = Vector2.ClampMagnitude(input, 1f);
    }

    void FixedUpdate()
    {
        Vector2 target = rb.position + input * speed * Time.fixedDeltaTime;

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        Vector2 c = cam.transform.position;
        target.x = Mathf.Clamp(target.x, c.x - halfW + padding, c.x + halfW - padding);
        target.y = Mathf.Clamp(target.y, c.y - halfH + padding, c.y + halfH - padding);

        rb.MovePosition(target);
    }
}
