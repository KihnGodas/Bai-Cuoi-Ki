using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Who the player fights: 1 or 2 enemies, plus per-battle rules.</summary>
[Serializable]
public class Encounter
{
    [Tooltip("Unique id, used to remember the outcome (e.g. 'L02_Dummy').")]
    public string id;
    public List<EnemyData> enemies = new List<EnemyData>();
    [Tooltip("L2 tutorial: bullets deal 1 damage and miss while HP < 5, so it cannot be lost.")]
    public bool tutorial;
    [Tooltip("Counts toward ActionMemory kills / spares. Off for every Ruins encounter (GDD).")]
    public bool countsTowardMemory;
}

/// <summary>
/// Hand-off between the overworld and the Battle scene: the encounter to fight and where to put
/// the player back afterwards.
/// </summary>
public static class BattleContext
{
    public const string BattleSceneName = "Battle";

    public static Encounter Current { get; private set; }
    public static string ReturnScene { get; private set; }
    public static Vector2 ReturnPosition { get; private set; }
    public static Vector2Int ReturnFacing { get; private set; } = Vector2Int.down;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Current = null;
        ReturnScene = null;
    }

    public static void Begin(Encounter encounter, string returnScene, Vector2 returnPosition, Vector2Int returnFacing)
    {
        Current = encounter;
        ReturnScene = returnScene;
        ReturnPosition = returnPosition;
        ReturnFacing = returnFacing;
    }

    public static void End() => Current = null;
}
