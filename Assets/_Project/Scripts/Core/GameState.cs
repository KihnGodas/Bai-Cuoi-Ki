using System.Collections.Generic;
using UnityEngine;

public enum EncounterOutcome
{
    None,
    Killed,
    Spared,
}

/// <summary>
/// Run-time state that survives scene loads: player stats, inventory, world flags (opened chests,
/// solved puzzles...), encounter outcomes (<see cref="ActionMemory"/>), play time and where to
/// respawn after a Game Over. <see cref="SaveSystem"/> writes / reads all of it.
/// </summary>
public static class GameState
{
    public static PlayerStats Player { get; private set; }
    public static Inventory Inventory { get; private set; }

    /// <summary>Seconds played (counted by <see cref="PlayTimeCounter"/>).</summary>
    public static float PlayTime { get; set; }

    /// <summary>Scene + spawn to restart from after a Game Over when there is no save yet.</summary>
    public static string RespawnScene { get; set; }
    public static string RespawnSpawnId { get; set; } = SpawnPoint.DefaultId;

    private static readonly HashSet<string> flags = new HashSet<string>();

    public static IEnumerable<string> Flags => flags;

    static GameState() => NewGame();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => NewGame();

    /// <summary>Fresh start: LV 1, empty bag, nothing remembered.</summary>
    public static void NewGame()
    {
        Player = new PlayerStats();
        Inventory = new Inventory(Player);
        PlayTime = 0f;
        flags.Clear();
        ActionMemory.Reset();
        RespawnScene = null;
        RespawnSpawnId = SpawnPoint.DefaultId;
    }

    /// <summary>Replaces the stats object (loading a save). The inventory is rebuilt for it.</summary>
    public static void SetPlayer(PlayerStats stats)
    {
        Player = stats;
        Inventory = new Inventory(Player);
    }

    // ---------------------------------------------------------------- Flags (chests, puzzles, story)

    public static bool HasFlag(string flag) => !string.IsNullOrEmpty(flag) && flags.Contains(flag);

    public static void SetFlag(string flag)
    {
        if (!string.IsNullOrEmpty(flag)) flags.Add(flag);
    }

    public static void ClearFlag(string flag) => flags.Remove(flag);

    public static void SetFlags(IEnumerable<string> values)
    {
        flags.Clear();
        foreach (var f in values) SetFlag(f);
    }

    // ---------------------------------------------------------------- Encounters

    public static EncounterOutcome GetOutcome(string encounterId) => ActionMemory.GetOutcome(encounterId);

    public static bool IsResolved(string encounterId) => GetOutcome(encounterId) != EncounterOutcome.None;

    public static void SetOutcome(string encounterId, EncounterOutcome outcome, bool countsTowardMemory) =>
        ActionMemory.Record(encounterId, outcome, countsTowardMemory);

    /// <summary>"h:mm" for the save menu.</summary>
    public static string FormatPlayTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        return $"{minutes / 60}:{minutes % 60:00}";
    }
}
