using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public GameObject prefab;
        public int count = 5;
        public int extraRandomCount = 0;
        public float interval = 0.4f;
        public float yMin = -2f;
        public float yMax = 2f;
        public bool sameYForWholeWave = true;
        public float delayBefore = 2f;
    }

    [SerializeField] Wave[] waves;
    [SerializeField] float spawnMargin = 2f;

    [Header("Modo")]
    [SerializeField] bool loop;
    [SerializeField] bool randomWaves;
    [SerializeField] float minRandomDelay = 2f;
    [SerializeField] float maxRandomDelay = 5f;

    [Header("Tope de spawn")]
    [Tooltip("El Level (el que mueve LevelScroller). Si está vacío, no hay tope.")]
    [SerializeField] Transform levelRoot;
    [Tooltip("Cuando el X del Level baja de este valor, dejan de salir enemigos. Debe ser mayor que End X del LevelScroller.")]
    [SerializeField] float stopSpawningAtLevelX = -90f;

    Camera cam;

    bool Closed => levelRoot != null && levelRoot.position.x <= stopSpawningAtLevelX;

    IEnumerator Start()
    {
        cam = Camera.main;
        if (waves.Length == 0) yield break;

        if (randomWaves)
        {
            int last = Random.Range(0, waves.Length);
            while (true)
            {
                int index = waves.Length > 1
                    ? (last + Random.Range(1, waves.Length)) % waves.Length
                    : 0;
                last = index;
                yield return new WaitForSeconds(Random.Range(minRandomDelay, maxRandomDelay));
                if (Closed) yield break;
                yield return RunWave(waves[index], false);
            }
        }

        do
        {
            foreach (var wave in waves)
            {
                if (Closed) yield break;
                yield return RunWave(wave, true);
            }
        }
        while (loop && !Closed);
    }

    IEnumerator RunWave(Wave wave, bool useDelay)
    {
        if (useDelay) yield return new WaitForSeconds(wave.delayBefore);

        int total = wave.count + Random.Range(0, wave.extraRandomCount + 1);
        float waveY = Random.Range(wave.yMin, wave.yMax);
        for (int i = 0; i < total; i++)
        {
            if (Closed) yield break;
            float y = wave.sameYForWholeWave ? waveY : Random.Range(wave.yMin, wave.yMax);
            float x = cam.transform.position.x + cam.orthographicSize * cam.aspect + spawnMargin;
            Instantiate(wave.prefab, new Vector3(x, y, 0f), Quaternion.identity);
            yield return new WaitForSeconds(wave.interval);
        }
    }
}
