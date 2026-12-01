using System;
using UnityEngine;

public class YYPowerUPManager : MonoBehaviour
{
    public static YYPowerUPManager Instance;

    [Header("Player Stats")]
    public float damageMultipier = 1f;
    public float attackSpeedMultiplier = 1f;

    private void Awake()
    {
        Instance = this;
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