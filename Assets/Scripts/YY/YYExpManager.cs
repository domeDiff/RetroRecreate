using UnityEngine;
using UnityEngine.UI;

public class YYExpManager : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("YYPlayer"))
        {

            YYUIMananger.Instance.YYExpManager(10);

            Destroy(gameObject);
        }
    }

}
