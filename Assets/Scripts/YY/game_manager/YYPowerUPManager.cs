using System;
using System.Collections.Generic;
using UnityEngine;

public class YYPowerUPManager : MonoBehaviour
{
    public static YYPowerUPManager Instance;

    [Header("Player Stats")]
    public float damageMultipier = 1f;
    public float attackSpeedMultiplier = 1f;
    public int projectileCount = 1;
    public int scoreMultiplier = 1;
    public float moveSpeedMulitplier = 1f;

    private Dictionary<YYUpgrades, int> upgradeLevels =
        new Dictionary<YYUpgrades, int>();

    private void Awake()
    {
        Instance = this;
    }

    public int GetUpgradeLevel(YYUpgrades upgrade)
    {
        if(upgradeLevels.TryGetValue(upgrade, out int level))
        {
            return level;
        }

        return 0;
    }

    public bool CanUpgrade(YYUpgrades upgrade)
    {
        if (upgrade == null)
            return false;

        return GetUpgradeLevel(upgrade) < upgrade.maxLevel;
    }

    public void ApplyUpgrade(YYUpgrades upgrade)
    {
        if (!CanUpgrade(upgrade))
            return;

        int currentLevel = GetUpgradeLevel(upgrade);

        upgradeLevels[upgrade] = currentLevel + 1;

        float value = upgrade.valuePerLevel;

        switch (upgrade.upgradeType)
        {
            case YYUpgradeType.Damage:
                damageMultipier += value;
                break;

            case YYUpgradeType.AttackSpeed:
                attackSpeedMultiplier += value;
                break;

            case YYUpgradeType.ProjectileCount:
                scoreMultiplier += Mathf.RoundToInt(value);
                break;

            case YYUpgradeType.MoveSpeed:
                moveSpeedMulitplier += value;
                break;

        }
    }
}