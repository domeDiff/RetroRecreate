
using UnityEngine;

public class YYExp : MonoBehaviour
{
    [SerializeField] private GameObject expPrefab;
    [SerializeField] private int expCount;
    public void InstantiateExp(bool isDead)
    {
        int expCount = Random.Range(0, 5);

        for(int i = 0; i < expCount; i++)
        {
            Instantiate(expPrefab, transform.position, Quaternion.identity);
        }

    
    }
}
