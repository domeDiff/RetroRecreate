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
        if (YYPowerUPManager.Instance == null)
        {
            Debug.LogError("PowerUPManager Instance is missing!");
            return;
        }

        if (allUpgrades == null || allUpgrades.Length == 0)
        {
            Debug.LogError("All Upgrades array is empty or not assigned!");
            return;
        }

        if (upgradeCards == null || upgradeCards.Length == 0)
        {
            Debug.LogError("Upgrade Cards array is empty or not assigned!");
            return;
        }

        List<YYUpgrades> availableUpgrades = new List<YYUpgrades>();

        foreach (YYUpgrades upgrade in allUpgrades)
        {
            if (upgrade == null)
            {
                Debug.LogError("One of the upgrades in All Upgrades is NULL!");
                continue;
            }

            if (YYPowerUPManager.Instance.CanUpgrade(upgrade))
            {
                availableUpgrades.Add(upgrade);
            }
        }

        for (int i = 0; i < upgradeCards.Length; i++)
        {
            if (upgradeCards[i] == null)
            {
                Debug.LogError("Upgrade Card at index " + i + " is NULL!");
                continue;
            }

            if (i < availableUpgrades.Count)
            {
                int randomIndex = Random.Range(0, availableUpgrades.Count);

                YYUpgrades selectedUpgrade = availableUpgrades[randomIndex];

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
