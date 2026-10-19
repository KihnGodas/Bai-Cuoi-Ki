using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Every <see cref="ItemData"/> in the game, so save files can turn item ids back into assets.
/// Lives at Resources/ItemDatabase.asset (built by "Tools ▸ Final Gem ▸ 11. Build Item Data").
/// </summary>
[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Final Gem/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public const string ResourcePath = "ItemDatabase";

    public List<ItemData> items = new List<ItemData>();

    private static ItemDatabase instance;
    private static Dictionary<string, ItemData> byId;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
        byId = null;
    }

    /// <summary>The item with this save id, or null (with a warning) if unknown.</summary>
    public static ItemData Get(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (byId == null)
        {
            byId = new Dictionary<string, ItemData>();
            instance = Resources.Load<ItemDatabase>(ResourcePath);
            if (instance == null)
            {
                Debug.LogError($"[ItemDatabase] Không có Resources/{ResourcePath}. Chạy 'Tools/Final Gem/11. Build Item Data'.");
                return null;
            }
            foreach (var item in instance.items)
            {
                if (item != null && !string.IsNullOrEmpty(item.id)) byId[item.id] = item;
            }
        }
        if (byId.TryGetValue(id, out var found)) return found;
        Debug.LogWarning($"[ItemDatabase] Không tìm thấy item id '{id}'.");
        return null;
    }
}
