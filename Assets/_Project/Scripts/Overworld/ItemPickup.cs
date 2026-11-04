using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Chest or item on the floor: Z gives its items (+ gold) once. Taken state is a
/// <see cref="GameState"/> flag, so it is saved. Floor items hide after being taken; chests
/// stay and switch to <see cref="openedSprite"/>.
/// </summary>
public class ItemPickup : MonoBehaviour, IInteractable
{
    [Tooltip("Unique id, e.g. 'L03_Chest'. Stored in the save file.")]
    [SerializeField] private string flagId;
    [SerializeField] private List<ItemData> items = new List<ItemData>();
    [SerializeField] private int gold;
    [Tooltip("Floor item: disappears once taken. Chest: stays, shows the opened sprite.")]
    [SerializeField] private bool hideWhenTaken;
    [SerializeField] private Sprite openedSprite;

    private bool Taken => GameState.HasFlag(flagId);

    private void Start()
    {
        if (!Taken) return;
        if (hideWhenTaken) gameObject.SetActive(false);
        else ShowOpened();
    }

    public void Interact(PlayerController player)
    {
        if (string.IsNullOrEmpty(flagId))
        {
            Debug.LogWarning($"[ItemPickup] '{name}' chưa có Flag Id.", this);
            return;
        }
        if (Taken)
        {
            DialogueRunner.Instance.Play(new[] { "* Bên trong trống rỗng." });
            return;
        }
        if (items.Count > GameState.Inventory.FreeSlots)
        {
            DialogueRunner.Instance.Play(new[] { "* Túi đồ của bạn đã đầy." });
            return;
        }

        var pages = new List<string>();
        foreach (var item in items)
        {
            if (GameState.Inventory.Add(item)) pages.Add($"* Bạn nhận được {item.displayName}.");
        }
        if (gold > 0)
        {
            GameState.Player.gold += gold;
            pages.Add($"* Bạn nhặt được {gold} Vàng.");
        }
        if (pages.Count == 0) pages.Add("* Bên trong trống rỗng.");
        else AudioManager.Play(Sfx.Item);
        GameState.SetFlag(flagId);

        if (hideWhenTaken) DialogueRunner.Instance.Play(pages, () => gameObject.SetActive(false));
        else
        {
            ShowOpened();
            DialogueRunner.Instance.Play(pages);
        }
    }

    private void ShowOpened()
    {
        if (openedSprite != null && TryGetComponent(out SpriteRenderer sr)) sr.sprite = openedSprite;
    }
}
