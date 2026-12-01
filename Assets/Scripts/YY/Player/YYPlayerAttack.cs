
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class YYPlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private float cooldown = 1f;
    [SerializeField] private GameObject ultPrefab;
 
    private float cooldownTimer = 0f;

    private void Update()
    {
        if(cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (Keyboard.current.uKey.wasPressedThisFrame)
        {
            Instantiate(ultPrefab, transform.position, Quaternion.identity);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("YYEnemy"))
            return;

        if (cooldownTimer > 0f)
            return;

        Debug.Log("Hit: " + collision.gameObject.name);

        GameObject bullet = Instantiate(prefab, transform.position, Quaternion.identity);

        
        if (bullet.TryGetComponent<YYBullet>(out var yYBullet))
        {
            yYBullet.EnemyPos(collision.transform.position);
        }

        cooldownTimer = cooldown;
    }
}
