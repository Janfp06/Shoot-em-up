using UnityEngine;

public class WingFlap : MonoBehaviour
{
    [System.Serializable]
    public class Wing
    {
        public Transform transform;
        public float phase;
    }

    [SerializeField] Wing[] wings;
    [SerializeField] float flapSpeed = 35f;
    [SerializeField] float minAngle = -15f;
    [SerializeField] float maxAngle = 45f;

    void Update()
    {
        foreach (var wing in wings)
        {
            float t = (Mathf.Sin(Time.time * flapSpeed + wing.phase) + 1f) * 0.5f;
            wing.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(minAngle, maxAngle, t));
        }
    }
}
