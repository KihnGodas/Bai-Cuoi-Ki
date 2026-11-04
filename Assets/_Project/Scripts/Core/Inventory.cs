using System.Collections.Generic;

/// <summary>
/// The bag (max <see cref="Capacity"/> items) plus the weapon / armor slots.
/// Every action returns the lines to show in the dialogue box (overworld) or battle text box.
/// Equipment bonuses are pushed into <see cref="PlayerStats"/>.
/// </summary>
public class Inventory
{
    public const int Capacity = 8;

    private readonly List<ItemData> items = new List<ItemData>();
    private readonly PlayerStats stats;

    public Inventory(PlayerStats owner)
    {
        stats = owner;
    }

    public IReadOnlyList<ItemData> Items => items;
    public int Count => items.Count;
    public int FreeSlots => Capacity - items.Count;
    public bool IsFull => items.Count >= Capacity;
    public ItemData Weapon { get; private set; }
    public ItemData Armor { get; private set; }

    public bool Add(ItemData item)
    {
        if (item == null || IsFull) return false;
        items.Add(item);
        return true;
    }

    public bool Contains(ItemData item) => item != null && items.Contains(item);

    /// <summary>Removes one copy (keys used on a door, relic pieces put on a pedestal).</summary>
    public bool Remove(ItemData item) => item != null && items.Remove(item);

    public void Clear()
    {
        items.Clear();
        Weapon = Armor = null;
        ApplyEquipment();
    }

    /// <summary>Puts items straight into the equipment slots (loading a save).</summary>
    public void SetEquipment(ItemData weapon, ItemData armor)
    {
        Weapon = weapon;
        Armor = armor;
        ApplyEquipment();
    }

    /// <summary>Uses / equips the item at <paramref name="index"/>.</summary>
    public List<string> Use(int index)
    {
        var item = items[index];
        switch (item.type)
        {
            case ItemType.Consumable:
            {
                items.RemoveAt(index);
                int before = stats.hp;
                if (item.healFull) stats.HealFull();
                else stats.Heal(item.healAmount);
                AudioManager.Play(Sfx.Heal);
                string healed = stats.hp >= stats.MaxHP ? "* HP của bạn đã đầy." : $"* Bạn hồi {stats.hp - before} HP.";
                return new List<string> { $"* Bạn dùng {item.displayName}.\n{healed}" };
            }
            case ItemType.Weapon:
            {
                var old = Weapon;
                Weapon = item;
                Swap(index, old);
                return new List<string> { $"* Bạn trang bị {item.displayName}." };
            }
            case ItemType.Armor:
            {
                var old = Armor;
                Armor = item;
                Swap(index, old);
                return new List<string> { $"* Bạn trang bị {item.displayName}." };
            }
            default:
                return new List<string> { "* Bạn không thể dùng vật này ở đây." };
        }
    }

    public List<string> Info(int index) => new List<string> { $"* \"{items[index].displayName}\"\n{items[index].description}" };

    public List<string> Drop(int index)
    {
        var item = items[index];
        if (item.type == ItemType.Key) return new List<string> { $"* Không thể vứt bỏ {item.displayName}." };
        items.RemoveAt(index);
        return new List<string> { $"* Bạn đã vứt bỏ {item.displayName}." };
    }

    /// <summary>The previously equipped item (if any) takes the slot of the new one.</summary>
    private void Swap(int index, ItemData previous)
    {
        if (previous != null) items[index] = previous;
        else items.RemoveAt(index);
        ApplyEquipment();
    }

    private void ApplyEquipment()
    {
        stats.weaponAttack = Weapon != null ? Weapon.attack : 0;
        stats.armorDefense = Armor != null ? Armor.defense : 0;
    }
}
