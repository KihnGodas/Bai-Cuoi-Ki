using UnityEngine;

public enum ItemType
{
    /// <summary>Used up: heals HP.</summary>
    Consumable,
    /// <summary>Equipped in the weapon slot (+AT).</summary>
    Weapon,
    /// <summary>Equipped in the armor slot (+DF).</summary>
    Armor,
    /// <summary>Story item (keys, relic pieces): cannot be used from the menu or dropped.</summary>
    Key,
}

/// <summary>
/// One item type. <see cref="id"/> is what save files store, so never change it after release;
/// the asset can be renamed freely. All items must be listed in <see cref="ItemDatabase"/>
/// (menu "Tools ▸ Final Gem ▸ 11. Build Item Data" does that).
/// </summary>
[CreateAssetMenu(fileName = "ITM_New", menuName = "Final Gem/Item")]
public class ItemData : ScriptableObject
{
    [Tooltip("Stable save id, e.g. 'rock_candy'.")]
    public string id;
    public string displayName = "Vật phẩm";
    [TextArea(2, 4)] public string description = "* Một vật phẩm.";
    public ItemType type = ItemType.Consumable;

    [Header("Consumable")]
    public int healAmount = 10;
    [Tooltip("Restores all HP (ignores Heal Amount).")]
    public bool healFull;

    [Header("Equipment")]
    public int attack;
    public int defense;
}
