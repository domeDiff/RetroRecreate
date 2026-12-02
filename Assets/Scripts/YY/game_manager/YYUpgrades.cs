using UnityEngine;
public enum YYUpgradeType
{
    Damage,
    AttackSpeed,
    ProjectileCount,
    ScoreMultiplier,
    MoveSpeed
}

[CreateAssetMenu(
    fileName = "NewUpgrade",
    menuName = "Bullet Heaven/Upgrade"
)]
public class YYUpgrades : ScriptableObject
{
    [Header("Upgrade Info")]
    public string upgradeName;
    [TextArea(2, 4)]
    public string description;
    public Sprite icon;

    [Header("Upgrade Settings")]
    public YYUpgradeType upgradeType;

    public float valuePerLevel = 0.1f;

    public int maxLevel = 5;
}
