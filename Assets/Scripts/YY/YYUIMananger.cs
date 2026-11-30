using System;
using UnityEngine;
using UnityEngine.UI;

public class YYUIMananger : MonoBehaviour
{
    [SerializeField] private Slider expCounter;
    [SerializeField] private int maxExpPoints = 100;

    public void YYExpManager(int expPoint)
    {
        expCounter.value = expPoint;

        if(expPoint >= maxExpPoints)
        {
            //displayUI

            ResetSlider();
        }
    }


    private void ResetSlider()
    {
        expCounter.value = 0;
    }
}
