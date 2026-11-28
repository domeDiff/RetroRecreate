
using Unity.VisualScripting;
using UnityEngine;

public class YYPlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    YYBullet yYBullet;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Hit: " + collision.gameObject.name);

        Instantiate(prefab, transform.position, Quaternion.identity);

        yYBullet.EnemyPos(collision.transform.position);
    }
}
