

using UnityEngine;

public class YYEnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnTimer = 3f;
    private Vector3 spawnPoint;


    private void Start()
    {
        GetNewSpawnPoint();
    }
    private void Update()
    {
        if (YYPlayer.Instance == null)
        {
            Debug.LogError("YYPlayer.Instance is NULL!");
            return;
        }

        if (YYPlayer.Instance.isDead)
            return;

        if (enemyPrefab == null)
        {
            Debug.LogError("Enemy Prefab is NOT assigned!");
            return;
        }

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
