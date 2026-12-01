using System;
using UnityEngine;
using UnityEngine.UI;

public class YYUIMananger : MonoBehaviour
{
    public static YYUIMananger Instance;
    [SerializeField] private Slider expCounter;
    [SerializeField] private GameObject mainPowerUPPanel;
    [SerializeField] private GameObject[] powerUPPanels;
    [SerializeField] private int maxExpPoints = 100;
    private int expScore = 0;
    private void Awake()
    {
        Instance = this;

        expCounter.minValue = 0;
        expCounter.maxValue = 100;
        expCounter.value = 0;
    }
    public void YYExpManager(int expPoint)
    {
        expScore += expPoint;

        expCounter.value = expScore;

        if(expScore >= maxExpPoints)
        {
            PowerUPPanel();

            expScore = 0;
            ResetSlider();
        }
    }


    private void ResetSlider()
    {
        expCounter.value = 0;
    }

    private void PowerUPPanel()
    {
        Time.timeScale = 0;
        mainPowerUPPanel.SetActive(true);

        foreach (GameObject powerUPPanel in powerUPPanels) {
            switch (powerUPPanel)
            {
                case 0: YYPowerUPManager.Instance.DecreaaseCooldown(0.5f);
                break;

                case 1: YYPowerUPManager.Instance.EveryXSecSpawn(1);
                    break;

                case 2: YYPowerUPManager.Instance.ScoreMultiplier(2);
                    break;
            }
        }
    }


    private void PowerUpPanel()
    {
    //
    }
}
