using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Cuando el nivel se para (ScrollControl.Stopped), apaga el spawner de enemigos
// y hace aparecer al jefe justo fuera de pantalla por la derecha.
public class BossRoom : MonoBehaviour
{
    [SerializeField] GameObject bossPrefab;
    [Tooltip("Empty colocado a la altura del suelo. Solo se usa su Y.")]
    [SerializeField] Transform groundMarker;
    [SerializeField] EnemySpawner spawnerToDisable;
    [SerializeField] float delayAfterStop = 1.5f;

    [Header("Música")]
    [Tooltip("El Audio Source de la música del nivel.")]
    [SerializeField] AudioSource music;
    [Tooltip("Audio Source con la pista del jefe (Play On Awake desactivado). Vacío = no cambia.")]
    [SerializeField] AudioSource bossMusic;
    [SerializeField] float musicFade = 1.5f;

    [Header("Victoria")]
    [Tooltip("Panel de UI desactivado que se muestra al matar al jefe.")]
    [SerializeField] GameObject victoryPanel;
    [SerializeField] float victoryDelay = 1.5f;
    [Tooltip("Segundos que se ve la victoria antes de volver al menú.")]
    [SerializeField] float returnToMenuDelay = 6f;
    [SerializeField] string menuScene = "Menu";
    [Tooltip("Distancia fuera del borde derecho de la cámara.")]
    [SerializeField] float offscreenMargin = 3f;

    IEnumerator Start()
    {
        // Espera a que el nivel frene del todo.
        yield return new WaitUntil(() => ScrollControl.Stopped);

        if (spawnerToDisable != null) spawnerToDisable.enabled = false;

        yield return new WaitForSeconds(delayAfterStop);

        Camera cam = Camera.main;
        float x = cam.transform.position.x + cam.orthographicSize * cam.aspect + offscreenMargin;
        if (music != null && bossMusic != null) StartCoroutine(SwapMusic());

        var boss = Instantiate(bossPrefab, new Vector3(x, groundMarker.position.y, 0f), Quaternion.identity);

        var death = boss.GetComponent<BossDeath>();
        if (death != null) death.Finished += OnBossDefeated;
    }

    IEnumerator SwapMusic()
    {
        float vol = music.volume;
        float bossVol = bossMusic.volume;

        for (float t = 0f; t < musicFade; t += Time.deltaTime)
        {
            music.volume = Mathf.Lerp(vol, 0f, t / musicFade);
            yield return null;
        }
        music.Stop();

        bossMusic.volume = 0f;
        bossMusic.loop = true;
        bossMusic.Play();
        for (float t = 0f; t < musicFade; t += Time.deltaTime)
        {
            bossMusic.volume = Mathf.Lerp(0f, bossVol, t / musicFade);
            yield return null;
        }
        bossMusic.volume = bossVol;
    }

    void OnBossDefeated()
    {
        StartCoroutine(ShowVictory());
    }

    IEnumerator ShowVictory()
    {
        yield return new WaitForSeconds(victoryDelay);
        if (victoryPanel != null) victoryPanel.SetActive(true);
        yield return new WaitForSecondsRealtime(returnToMenuDelay);
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}
