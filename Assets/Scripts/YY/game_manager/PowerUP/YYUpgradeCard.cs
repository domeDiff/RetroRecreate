using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class YYUpgradeCard : MonoBehaviour
{
    [SerializeField] private Image upgradeIcon;
    [SerializeField] private TMP_Text upgradeName;
    [SerializeField] private TMP_Text upgradeDescription;
    [SerializeField] private TMP_Text upgradeLevel;

    private YYUpgrades currentUpgrade;

    public void Setup(YYUpgrades upgrade)
    {
        currentUpgrade = upgrade;

        upgradeIcon.sprite = upgrade.icon;
        upgradeName.text = upgrade.upgradeName;
        upgradeDescription.text = upgrade.description;

        int level = YYPowerUPManager.Instance.GetUpgradeLevel(upgrade);

        upgradeLevel.text = "Level: " + level + " / " + upgrade.maxLevel;

    }

    public void SelectUpgrade()
    {
        if (currentUpgrade == null)
            return;

        YYUIMananger.Instance.SelectUpgade(currentUpgrade);
    }
}
