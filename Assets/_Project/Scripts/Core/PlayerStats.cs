using UnityEngine;

/// <summary>
/// The player's RPG numbers (GDD formulas):
///   HP = 16 + 4·LV (LV 20 → 99), AT = 8 + 2·LV, DF = 1 + ⌊(LV − 1) / 4⌋, plus equipment.
/// Equipment bonuses (weaponAttack / armorDefense) are set by <see cref="Inventory"/>.
/// </summary>
[System.Serializable]
public class PlayerStats
{
    public const int MaxLevel = 20;

    /// <summary>Total EXP needed to reach LV (index = LV − 1).</summary>
    private static readonly int[] ExpTable =
    {
        0, 10, 30, 70, 120, 200, 300, 500, 800, 1200,
        1700, 2500, 3500, 5000, 7000, 10000, 15000, 25000, 50000, 99999,
    };

    public string name = "Cô bé";
    public int level = 1;
    public int exp;
    public int gold;
    public int hp;
    public int weaponAttack;
    public int armorDefense;

    public PlayerStats()
    {
        hp = MaxHP;
    }

    public int MaxHP => MaxHPAt(level);
    public int Attack => 8 + 2 * level + weaponAttack;
    public int Defense => 1 + (level - 1) / 4 + armorDefense;
    public bool IsDead => hp <= 0;

    /// <summary>EXP still missing for the next LV (0 at max level).</summary>
    public int ExpToNext => level >= MaxLevel ? 0 : ExpTable[level] - exp;

    public static int MaxHPAt(int lv) => lv >= MaxLevel ? 99 : 16 + 4 * lv;

    public static int LevelForExp(int totalExp)
    {
        int lv = 1;
        while (lv < MaxLevel && totalExp >= ExpTable[lv]) lv++;
        return lv;
    }

    /// <summary>Adds EXP and levels up as needed. Returns the number of levels gained.</summary>
    public int AddExp(int amount)
    {
        if (amount <= 0) return 0;
        exp += amount;
        int newLevel = LevelForExp(exp);
        int gained = newLevel - level;
        if (gained > 0)
        {
            // Keep the HP lost so far; the extra max HP is added on top.
            hp += MaxHPAt(newLevel) - MaxHP;
            level = newLevel;
        }
        return gained;
    }

    public void TakeDamage(int amount) => hp = Mathf.Max(0, hp - amount);

    public void Heal(int amount) => hp = Mathf.Min(MaxHP, hp + amount);

    public void HealFull() => hp = MaxHP;
}
