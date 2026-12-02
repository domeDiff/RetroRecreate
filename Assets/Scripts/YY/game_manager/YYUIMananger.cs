using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class YYUIMananger : MonoBehaviour
{
    public static YYUIMananger Instance;
    [SerializeField] private Slider expCounter;
    [SerializeField] private GameObject mainPowerUPPanel;
    [SerializeField] private int maxExpPoints = 100;

    [Header("Upgrade Settings")]
    [SerializeField] private YYUpgrades[] allUpgrades;
    [SerializeField] private YYUpgradeCard[] upgradeCards;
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
        ShowRandomUpgrades();
    }

    public void SelectUpgade(YYUpgrades upgrade)
    {
        YYPowerUPManager.Instance.ApplyUpgrade(upgrade);

        mainPowerUPPanel.SetActive(false);

        Time.timeScale = 1;
    }

    private void ShowRandomUpgrades()
    {
        List<YYUpgrades> availableUpgrades =
            new List<YYUpgrades>();

        foreach (YYUpgrades upgrade in allUpgrades)
        {
            if (YYPowerUPManager.Instance.CanUpgrade(upgrade))
            {
                availableUpgrades.Add(upgrade);
            }
        }

        for (int i = 0; i < upgradeCards.Length; i++)
        {
            if (i < availableUpgrades.Count)
            {
                int randomIndex = Random.Range(
                    0, availableUpgrades.Count
                );

                YYUpgrades selectedUpgrade =
                    availableUpgrades[randomIndex];

                availableUpgrades.RemoveAt(randomIndex);

                upgradeCards[i].gameObject.SetActive(true);
                upgradeCards[i].Setup(selectedUpgrade);
            }
            else
            {
                upgradeCards[i].gameObject.SetActive(false);
            }
        }
    }
}
