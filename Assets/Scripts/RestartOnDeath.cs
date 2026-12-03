using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Health))]
public class RestartOnDeath : MonoBehaviour
{
    [SerializeField] float delay = 1.5f;

    void Awake()
    {
        GetComponent<Health>().Died += OnDied;
    }

    void OnDied(Health health)
    {
        foreach (var r in GetComponentsInChildren<SpriteRenderer>()) r.enabled = false;
        foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
        foreach (var b in GetComponentsInChildren<Behaviour>())
        {
            if (b != this) b.enabled = false;
        }
        StartCoroutine(Restart());
    }

    IEnumerator Restart()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
