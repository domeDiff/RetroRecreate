using Unity.VisualScripting;
using UnityEngine;

public class YYBullet : MonoBehaviour
{
    public void EnemyPos(Vector2 enemyPos)
    {
        transform.position = Vector2.MoveTowards(transform.position, enemyPos, .5f);
    }
}
