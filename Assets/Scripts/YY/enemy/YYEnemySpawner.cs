

using UnityEngine;

public class YYEnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject player;
    [SerializeField] private float spawnTimer = 3f;
    private Vector3 spawnPoint;


    private void Update()
    {
        if (player == null)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0)
        {
            Instantiate(enemyPrefab, spawnPoint, Quaternion.identity);
            spawnTimer = 3f;
        }

        GetNewSpawnPoint();
    }

    private Vector3 GetNewSpawnPoint()
    {
        int value = Random.Range(0, 2) == 0 ? 12 : -12;
        return spawnPoint = new Vector3(Random.Range(-20f, 20f), value , 0f);
    }
}
