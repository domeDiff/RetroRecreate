using System;
using System.ComponentModel.Design.Serialization;
using Unity.VisualScripting;
using UnityEngine;

public class YYBullet : MonoBehaviour
{
    private Vector3 enemyPos;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float cooldown = 1f;
    public void EnemyPos(Vector3 position)
    {
        enemyPos = position;
    }

    private void Update()
    {
        cooldown -= Time.deltaTime;

        if(cooldown <= 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, enemyPos, speed * Time.deltaTime);
            cooldown = 1f;
        }

    }
}
