using NUnit.Framework;

namespace FinalGem.Tests
{
    /// <summary>
    /// GDD formulas: HP = 16 + 4·LV (LV 20 → 99), AT = 8 + 2·LV, DF = 1 + ⌊(LV − 1) / 4⌋,
    /// plus equipment bonuses. The EXP table must match README section 6.
    /// </summary>
    public class PlayerStatsTests
    {
        [Test]
        public void Constructor_StartsAtLevelOneWithFullHp()
        {
            var stats = new PlayerStats();

            Assert.AreEqual(1, stats.level);
            Assert.AreEqual(0, stats.exp);
            Assert.AreEqual(20, stats.hp);
            Assert.AreEqual(20, stats.MaxHP);
            Assert.IsFalse(stats.IsDead);
        }

        [TestCase(1, 20)]
        [TestCase(2, 24)]
        [TestCase(3, 28)]
        [TestCase(4, 32)]
        [TestCase(5, 36)]
        [TestCase(18, 88)]
        [TestCase(19, 92)]
        [TestCase(20, 99)]
        [TestCase(25, 99)]
        public void MaxHPAt_FollowsFormulaAndCapsAt99(int level, int expected)
        {
            Assert.AreEqual(expected, PlayerStats.MaxHPAt(level));
        }

        [TestCase(1, 0, 10)]
        [TestCase(1, 3, 13)]
        [TestCase(4, 0, 16)]
        [TestCase(4, 3, 19)]
        [TestCase(20, 3, 51)]
        public void Attack_IsBasePlusWeapon(int level, int weapon, int expected)
        {
            var stats = new PlayerStats { level = level, weaponAttack = weapon };

            Assert.AreEqual(expected, stats.Attack);
        }

        [TestCase(1, 0, 1)]
        [TestCase(2, 0, 1)]
        [TestCase(4, 0, 1)]
        [TestCase(5, 0, 2)]
        [TestCase(8, 0, 2)]
        [TestCase(9, 0, 3)]
        [TestCase(20, 0, 5)]
        [TestCase(1, 2, 3)]
        [TestCase(5, 2, 4)]
        public void Defense_IsBasePlusArmorWithFloorDivision(int level, int armor, int expected)
        {
            var stats = new PlayerStats { level = level, armorDefense = armor };

            Assert.AreEqual(expected, stats.Defense);
        }

        // Boundaries of the EXP table (index = LV - 1).
        [TestCase(0, 1)]
        [TestCase(9, 1)]
        [TestCase(10, 2)]
        [TestCase(29, 2)]
        [TestCase(30, 3)]
        [TestCase(69, 3)]
        [TestCase(70, 4)]
        [TestCase(119, 4)]
        [TestCase(120, 5)]
        [TestCase(199, 5)]
        [TestCase(200, 6)]
        [TestCase(299, 6)]
        [TestCase(300, 7)]
        [TestCase(499, 7)]
        [TestCase(500, 8)]
        [TestCase(799, 8)]
        [TestCase(800, 9)]
        [TestCase(1199, 9)]
        [TestCase(1200, 10)]
        [TestCase(1699, 10)]
        [TestCase(1700, 11)]
        [TestCase(2499, 11)]
        [TestCase(2500, 12)]
        [TestCase(3499, 12)]
        [TestCase(3500, 13)]
        [TestCase(4999, 13)]
        [TestCase(5000, 14)]
        [TestCase(6999, 14)]
        [TestCase(7000, 15)]
        [TestCase(9999, 15)]
        [TestCase(10000, 16)]
        [TestCase(14999, 16)]
        [TestCase(15000, 17)]
        [TestCase(24999, 17)]
        [TestCase(25000, 18)]
        [TestCase(49999, 18)]
        [TestCase(50000, 19)]
        [TestCase(99998, 19)]
        [TestCase(99999, 20)]
        [TestCase(int.MaxValue, 20)]
        public void LevelForExp_UsesReadmeTable(int totalExp, int expectedLevel)
        {
            Assert.AreEqual(expectedLevel, PlayerStats.LevelForExp(totalExp));
        }

        [Test]
        public void ExpToNext_ReportsMissingExpAndZeroAtMaxLevel()
        {
            Assert.AreEqual(10, new PlayerStats { level = 1, exp = 0 }.ExpToNext);
            Assert.AreEqual(5, new PlayerStats { level = 1, exp = 5 }.ExpToNext);
            Assert.AreEqual(20, new PlayerStats { level = 2, exp = 10 }.ExpToNext);

            var maxed = new PlayerStats { level = PlayerStats.MaxLevel, exp = 99999 };
            Assert.AreEqual(0, maxed.ExpToNext);
        }

        [Test]
        public void AddExp_LevelsUpAndAddsTheExtraMaxHp()
        {
            var stats = new PlayerStats();

            int gained = stats.AddExp(10);

            Assert.AreEqual(1, gained);
            Assert.AreEqual(2, stats.level);
            Assert.AreEqual(10, stats.exp);
            Assert.AreEqual(24, stats.hp);
            Assert.AreEqual(24, stats.MaxHP);
        }

        [Test]
        public void AddExp_KeepsDamageAlreadyTaken()
        {
            var stats = new PlayerStats { hp = 10 };

            stats.AddExp(10);

            Assert.AreEqual(2, stats.level);
            Assert.AreEqual(14, stats.hp);
            Assert.AreEqual(24, stats.MaxHP);
        }

        [Test]
        public void AddExp_CanGainSeveralLevelsAtOnce()
        {
            var stats = new PlayerStats();

            int gained = stats.AddExp(70);

            Assert.AreEqual(3, gained);
            Assert.AreEqual(4, stats.level);
            Assert.AreEqual(32, stats.hp);
            Assert.AreEqual(70, stats.exp);
        }

        [Test]
        public void AddExp_IgnoresZeroAndNegativeAmounts()
        {
            var stats = new PlayerStats { exp = 5 };

            Assert.AreEqual(0, stats.AddExp(0));
            Assert.AreEqual(0, stats.AddExp(-20));
            Assert.AreEqual(1, stats.level);
            Assert.AreEqual(5, stats.exp);
        }

        [Test]
        public void AddExp_AtMaxLevelDoesNotChangeLevelOrHp()
        {
            var stats = new PlayerStats { level = PlayerStats.MaxLevel, exp = 99999, hp = 50 };

            int gained = stats.AddExp(1000);

            Assert.AreEqual(0, gained);
            Assert.AreEqual(PlayerStats.MaxLevel, stats.level);
            Assert.AreEqual(99999 + 1000, stats.exp);
            Assert.AreEqual(50, stats.hp);
        }

        [Test]
        public void TakeDamage_ClampsAtZeroAndHealCapsAtMaxHp()
        {
            var stats = new PlayerStats();

            stats.TakeDamage(5);
            Assert.AreEqual(15, stats.hp);
            Assert.IsFalse(stats.IsDead);

            stats.TakeDamage(999);
            Assert.AreEqual(0, stats.hp);
            Assert.IsTrue(stats.IsDead);

            stats.Heal(5);
            Assert.AreEqual(5, stats.hp);
            Assert.IsFalse(stats.IsDead);

            stats.Heal(999);
            Assert.AreEqual(20, stats.hp);

            stats.HealFull();
            Assert.AreEqual(20, stats.hp);
        }
    }
}
