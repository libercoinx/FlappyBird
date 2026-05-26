using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePairPrefab;
    public float spawnInterval = 2f;
    public float initialDelay = 1.0f;
    public float minY = -1.5f;
    public float maxY = 1.5f;

    private float timer;
    private bool started;

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
        {
            return;
        }

        timer += Time.deltaTime;

        float required = started ? spawnInterval : initialDelay;
        if (timer < required)
        {
            return;
        }

        timer = 0f;
        started = true;
        SpawnPipe();
    }

    private void SpawnPipe()
    {
        if (pipePairPrefab == null)
        {
            return;
        }

        float y = Random.Range(minY, maxY);
        Vector3 spawnPosition = new Vector3(transform.position.x, y, 0f);
        Instantiate(pipePairPrefab, spawnPosition, Quaternion.identity);
    }
}
