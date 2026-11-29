
using UnityEngine;

public class YYExp : MonoBehaviour
{
    [SerializeField] private GameObject expPrefab;
    [SerializeField] private float spawnRadius = 0.5f;
    public void InstantiateExp(bool isDead)
    {
        int expCount = Random.Range(0, 5);

        for(int i = 0; i < expCount; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;

            Vector3 spawnpoint = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0f);

            Instantiate(expPrefab, spawnpoint, Quaternion.identity);
        }

    
    }
}
