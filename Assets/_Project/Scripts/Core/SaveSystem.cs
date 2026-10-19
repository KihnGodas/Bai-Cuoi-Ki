using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Everything written to the save file (JSON).</summary>
[Serializable]
public class SaveData
{
    public const int CurrentVersion = 1;

    public int version = CurrentVersion;
    public string savedAt;
    public float playTime;

    // Where
    public string scene;
    public string spawnId;
    public string locationName;

    // Player
    public PlayerStats player;
    public List<string> items = new List<string>();
    public string weapon;
    public string armor;

    // World
    public List<string> flags = new List<string>();
    public List<string> encounterIds = new List<string>();
    public List<EncounterOutcome> encounterOutcomes = new List<EncounterOutcome>();
    public int kills;
    public int spares;
    public bool memoryActive;
}

/// <summary>
/// Single save slot as JSON in <see cref="Application.persistentDataPath"/>. Saving happens at
/// <see cref="SavePoint"/>s (campfires); loading restores <see cref="GameState"/> and returns the
/// scene + spawn to continue from. Writes go to a temp file first so a crash never leaves a
/// half-written save.
/// </summary>
public static class SaveSystem
{
    private const string FileName = "save0.json";

    public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    public static bool HasSave => File.Exists(FilePath);

    public static bool Save(string scene, string spawnId, string locationName)
    {
        var data = new SaveData
        {
            savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            playTime = GameState.PlayTime,
            scene = scene,
            spawnId = spawnId,
            locationName = locationName,
            player = GameState.Player,
            weapon = GameState.Inventory.Weapon != null ? GameState.Inventory.Weapon.id : null,
            armor = GameState.Inventory.Armor != null ? GameState.Inventory.Armor.id : null,
        };
        foreach (var item in GameState.Inventory.Items) data.items.Add(item.id);
        data.flags.AddRange(GameState.Flags);
        ActionMemory.Export(data.encounterIds, data.encounterOutcomes, out data.kills, out data.spares, out data.memoryActive);

        try
        {
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonUtility.ToJson(data, true));
            File.Copy(tmp, FilePath, true);
            File.Delete(tmp);
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] Lưu thất bại: {e.Message}");
            return false;
        }

        GameState.RespawnScene = scene;
        GameState.RespawnSpawnId = spawnId;
        return true;
    }

    /// <summary>Reads the save file without applying it (for the save / continue menus).</summary>
    public static SaveData Peek()
    {
        if (!HasSave) return null;
        try
        {
            var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
            return data != null && data.player != null && !string.IsNullOrEmpty(data.scene) ? data : null;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] File save bị lỗi: {e.Message}");
            return null;
        }
    }

    /// <summary>Restores <see cref="GameState"/> from the save. Load the returned scene / spawn afterwards.</summary>
    public static bool TryLoad(out SaveData data)
    {
        data = Peek();
        if (data == null) return false;

        GameState.NewGame();
        GameState.SetPlayer(data.player);
        GameState.PlayTime = data.playTime;
        var inventory = GameState.Inventory;
        foreach (var id in data.items) inventory.Add(ItemDatabase.Get(id));
        inventory.SetEquipment(ItemDatabase.Get(data.weapon), ItemDatabase.Get(data.armor));
        GameState.SetFlags(data.flags);
        ActionMemory.Import(data.encounterIds, data.encounterOutcomes, data.kills, data.spares, data.memoryActive);
        GameState.RespawnScene = data.scene;
        GameState.RespawnSpawnId = data.spawnId;
        return true;
    }

    public static void Delete()
    {
        if (HasSave) File.Delete(FilePath);
    }
}
