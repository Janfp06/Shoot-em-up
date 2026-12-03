using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [Header("Cuerpo")]
    [SerializeField] SpriteRenderer body;
    [SerializeField] Sprite spriteNeutral;
    [SerializeField] Sprite spriteUp;
    [SerializeField] Sprite spriteDown;
    [SerializeField] float verticalThreshold = 0.1f;

    [Header("Alas")]
    [SerializeField] Transform wingsRoot;
    [SerializeField] Transform wingFront;
    [SerializeField] Transform wingBack;
    [SerializeField] float flapSpeed = 30f;
    [SerializeField] float minAngle = -15f;
    [SerializeField] float maxAngle = 45f;
    [SerializeField] float backWingPhase = 0.6f;

    [Header("Posicion de las alas por pose")]
    [SerializeField] Vector2 anchorNeutral;
    [SerializeField] Vector2 anchorUp;
    [SerializeField] Vector2 anchorDown;

    void Update()
    {
        float v = Input.GetAxisRaw("Vertical");
        if (v > verticalThreshold) SetPose(spriteUp, anchorUp);
        else if (v < -verticalThreshold) SetPose(spriteDown, anchorDown);
        else SetPose(spriteNeutral, anchorNeutral);

        Flap(wingFront, 0f);
        Flap(wingBack, backWingPhase);
    }

    void SetPose(Sprite sprite, Vector2 anchor)
    {
        body.sprite = sprite;
        wingsRoot.localPosition = anchor;
    }

    void Flap(Transform wing, float phase)
    {
        float t = (Mathf.Sin(Time.time * flapSpeed + phase) + 1f) * 0.5f;
        wing.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(minAngle, maxAngle, t));
    }
}