using UnityEngine;

// Marca el punto al que apuntan los enemigos. Ponlo en un Empty hijo del jugador.
public class AimPoint : MonoBehaviour
{
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.2f);
    }
}
