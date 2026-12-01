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
        if (!CanUpgrade(upgrade))
            return;

        int currentLevel = GetUpgradeLevel(upgrade);

        upgradeLevels[upgrade] = currentLevel + 1;

        switch()
    }

    public void DecreaaseCooldown(float newCooldown)
    {

    }

    public void EveryXSecSpawn(int spawnAttack)
    {

    }

    public void ScoreMultiplier(int multiplier)
    {

    }
}