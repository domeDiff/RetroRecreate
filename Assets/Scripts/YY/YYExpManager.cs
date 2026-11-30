using UnityEngine;
using UnityEngine.UI;

public class YYExpManager : MonoBehaviour
{
    private YYUIMananger yYUIMananger;
    private int expScore = 0;

    private void Start()
    {
        yYUIMananger = FindFirstObjectByType<YYUIMananger>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("YYPlayer"))
        {
            expScore += 10;

            yYUIMananger.YYExpManager(expScore);
        }
    }

}
