using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Pedestal with one <see cref="RelicSlot"/> per relic piece (child objects, in slot order).
/// Pressing Z on a slot cycles through the pieces the player carries: empty → 1st piece →
/// next piece → … → empty (the piece in the slot goes back to the bag). When every slot holds
/// its piece (<see cref="pieces"/>[i] in slot i) the pedestal turns on for good.
/// What sits in each slot is stored as flags "&lt;flagId&gt;_slot&lt;i&gt;=&lt;item id&gt;", so
/// pieces left on the pedestal are not lost after a save.
/// </summary>
public class RelicPedestal : SignalSource
{
    [Tooltip("Unique id (e.g. 'L09_Pedestal').")]
    [SerializeField] private string flagId = "Pedestal";
    [Tooltip("Correct piece for each slot, in slot order.")]
    [SerializeField] private List<ItemData> pieces = new List<ItemData>();
    [Tooltip("Sprite shown in a slot for each piece (same order as Pieces).")]
    [SerializeField] private List<Sprite> pieceSprites = new List<Sprite>();

    private RelicSlot[] slots;

    private string SolvedFlag => flagId + "_solved";

    protected override void Awake()
    {
        base.Awake();
        slots = GetComponentsInChildren<RelicSlot>();
        if (slots.Length != pieces.Count)
        {
            Debug.LogWarning($"[RelicPedestal] '{name}' có {slots.Length} hốc nhưng {pieces.Count} mảnh.", this);
        }
    }

    private void Start()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            string prefix = SlotFlagPrefix(i);
            string flag = GameState.Flags.FirstOrDefault(f => f.StartsWith(prefix));
            Show(i, flag != null ? ItemDatabase.Get(flag.Substring(prefix.Length)) : null);
        }
        if (GameState.HasFlag(SolvedFlag)) SetOn(true);
    }

    public void Use(RelicSlot slot)
    {
        if (IsOn)
        {
            DialogueRunner.Instance.Play(new[] { "* Các mảnh phù điêu đã khớp vào nhau." });
            return;
        }

        int index = System.Array.IndexOf(slots, slot);
        var bag = GameState.Inventory;
        var current = slot.Piece;
        int from = current != null ? pieces.IndexOf(current) : -1;
        var next = pieces.Skip(from + 1).FirstOrDefault(p => bag.Contains(p));

        if (current == null && next == null)
        {
            DialogueRunner.Instance.Play(new[] { "* Một hốc đá trống.\n* Có vẻ thứ gì đó từng được đặt ở đây." });
            return;
        }
        if (current != null && next == null && bag.IsFull)
        {
            DialogueRunner.Instance.Play(new[] { "* Túi đồ của bạn đã đầy." });
            return;
        }

        var pages = new List<string>();
        if (next != null) bag.Remove(next);
        if (current != null)
        {
            bag.Add(current);
            pages.Add($"* Bạn lấy lại {current.displayName}.");
        }
        if (next != null) pages.Add($"* Bạn đặt {next.displayName} vào hốc đá.");
        AudioManager.Play(Sfx.Relic);
        Store(index, next);

        if (slots.All(s => s.Piece != null))
        {
            if (IsSolved())
            {
                GameState.SetFlag(SolvedFlag);
                SetOn(true);
                AudioManager.Play(Sfx.Solved);
                pages.Add("* (Các mảnh phù điêu khớp vào nhau và phát sáng...)");
            }
            else
            {
                pages.Add("* (Không có gì xảy ra...)\n* (Có lẽ thứ tự chưa đúng.)");
            }
        }
        DialogueRunner.Instance.Play(new[] { string.Join("\n", pages.Take(2)) }.Concat(pages.Skip(2)));
    }

    private bool IsSolved()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i >= pieces.Count || slots[i].Piece != pieces[i]) return false;
        }
        return true;
    }

    private void Store(int index, ItemData piece)
    {
        string prefix = SlotFlagPrefix(index);
        foreach (var f in GameState.Flags.Where(f => f.StartsWith(prefix)).ToList()) GameState.ClearFlag(f);
        if (piece != null) GameState.SetFlag(prefix + piece.id);
        Show(index, piece);
    }

    private void Show(int index, ItemData piece)
    {
        int p = piece != null ? pieces.IndexOf(piece) : -1;
        slots[index].Show(piece, p >= 0 && p < pieceSprites.Count ? pieceSprites[p] : null);
    }

    private string SlotFlagPrefix(int index) => $"{flagId}_slot{index}=";
}
