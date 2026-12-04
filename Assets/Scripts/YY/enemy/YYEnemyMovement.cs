
using UnityEngine;

public class YYEnemyMovement : MonoBehaviour
{
 
    [SerializeField] private float moveSpeed = 3f;


    private Transform player;
    private YYExp yYExp;
    private void Awake()
    {
        yYExp = GetComponent<YYExp>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("YYPlayer");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (player == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("YYPlayer"))
        {
            collision.gameObject.SetActive(false);
            YYPlayer.Instance.Death();
        }

        else if (collision.CompareTag("Bullet"))
        {
            if(yYExp != null)
            {
                yYExp.InstantiateExp(true);
            }
            Destroy(gameObject);

        }
    }
}
