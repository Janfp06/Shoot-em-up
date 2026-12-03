using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerIntro : MonoBehaviour
{
    [SerializeField] float duration = 1.5f;
    [SerializeField] float offscreenMargin = 2f;
    [SerializeField] AnimationCurve easing = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    IEnumerator Start()
    {
        var controller = GetComponent<PlayerController>();
        var shooter = GetComponent<PlayerShooter>();
        var rb = GetComponent<Rigidbody2D>();
        var cam = Camera.main;

        // La posicion donde colocas al jugador en la escena es la final.
        Vector2 end = rb.position;
        float left = cam.transform.position.x - cam.orthographicSize * cam.aspect - offscreenMargin;
        Vector2 start = new Vector2(left, end.y);

        controller.enabled = false;
        shooter.enabled = false;
        rb.position = start;
        transform.position = start;

        float t = 0f;
        while (t < duration)
        {
            t += Time.fixedDeltaTime;
            rb.MovePosition(Vector2.Lerp(start, end, easing.Evaluate(t / duration)));
            yield return new WaitForFixedUpdate();
        }

        rb.MovePosition(end);
        controller.enabled = true;
        shooter.enabled = true;
    }
}
