using UnityEngine;
using UnityEngine.UI;

public class YYExpManager : MonoBehaviour
{
    [SerializeField] private Slider expSlider;
    private float expScore = 0f;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("YYPlayer"))
        {
            expScore += 10;

            expSlider.value = expScore;

            if(expSlider.value == 100)
            {
                //call ui
                ResetSlider();
            }
            Destroy(gameObject);
        }
    }

    private void ResetSlider()
    {
        expSlider.value = 0f;
        expScore = 0f;
    }
}
