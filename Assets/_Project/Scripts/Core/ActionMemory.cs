using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Remembers what the player did to every encounter (killed / spared) by encounter id, and
/// counts the ones flagged <c>countsTowardMemory</c>. Ruins encounters do not count; the memory
/// is switched on for good after the L10 gate (<see cref="Activate"/>), and later areas will
/// change dialogue / music / difficulty from <see cref="Kills"/> and <see cref="Spares"/>.
/// </summary>
public static class ActionMemory
{
    private static readonly Dictionary<string, EncounterOutcome> outcomes = new Dictionary<string, EncounterOutcome>();

    public static int Kills { get; private set; }
    public static int Spares { get; private set; }
    /// <summary>True once the player has passed the end of the Ruins (permanent).</summary>
    public static bool IsActive { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        outcomes.Clear();
        Kills = Spares = 0;
        IsActive = false;
    }

    public static EncounterOutcome GetOutcome(string encounterId) =>
        !string.IsNullOrEmpty(encounterId) && outcomes.TryGetValue(encounterId, out var o) ? o : EncounterOutcome.None;

    public static void Record(string encounterId, EncounterOutcome outcome, bool countsTowardMemory)
    {
        if (string.IsNullOrEmpty(encounterId) || outcome == EncounterOutcome.None) return;
        bool firstTime = !outcomes.ContainsKey(encounterId);
        outcomes[encounterId] = outcome;
        if (!firstTime || !countsTowardMemory) return;
        if (outcome == EncounterOutcome.Killed) Kills++;
        else Spares++;
    }

    public static void Activate() => IsActive = true;

    // ---------------------------------------------------------------- Save / load

    public static void Export(List<string> ids, List<EncounterOutcome> results, out int kills, out int spares, out bool active)
    {
        foreach (var pair in outcomes)
        {
            ids.Add(pair.Key);
            results.Add(pair.Value);
        }
        kills = Kills;
        spares = Spares;
        active = IsActive;
    }

    public static void Import(List<string> ids, List<EncounterOutcome> results, int kills, int spares, bool active)
    {
        Reset();
        for (int i = 0; i < ids.Count && i < results.Count; i++) outcomes[ids[i]] = results[i];
        Kills = kills;
        Spares = spares;
        IsActive = active;
    }
}
