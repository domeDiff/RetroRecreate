using Unity.VisualScripting;
using UnityEngine;

public class YYBullet : MonoBehaviour
{
    public void EnemyPos(Vector3 enemyPos)
    {
        transform.position = Vector3.MoveTowards(transform.position, enemyPos, .5f);
    }
}
