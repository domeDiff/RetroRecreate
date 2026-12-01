using System;
using System.ComponentModel.Design.Serialization;
using Unity.VisualScripting;
using UnityEngine;

public class YYBullet : MonoBehaviour
{
    private Vector3 enemyPos;
    [SerializeField] private float speed = 5f;
    public void EnemyPos(Vector3 position)
    {
        enemyPos = position;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, enemyPos, speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("YYEnemy"))
        {
            Destroy(gameObject);
        }
    }
}
