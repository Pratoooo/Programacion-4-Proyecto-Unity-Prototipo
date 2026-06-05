using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject[] itemsToSpawn;
    public float spawnInterval = 1f;
    public float xLimit = 8f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnItem();
            timer = 0f;
        }
    }

    void SpawnItem()
    {
        if (itemsToSpawn.Length == 0) return;

        int randomIndex = Random.Range(0, itemsToSpawn.Length);
        float randomX = Random.Range(-xLimit, xLimit);

        // Spawnea de forma relativa a la posición real de tu Spawner
        Vector3 spawnPos = transform.position + new Vector3(randomX, 0f, 0f);

        Instantiate(itemsToSpawn[randomIndex], spawnPos, Quaternion.identity);
    }
}