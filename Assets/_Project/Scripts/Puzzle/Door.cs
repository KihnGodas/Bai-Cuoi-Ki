using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stone door / spike gate. Opens from its <see cref="SignalSource"/> inputs (all or any of
/// them) and/or a key item (press Z while holding it). Closed = solid collider; open = collider
/// off and <see cref="openSprite"/> (no open sprite: the renderer hides, the door "sinks").
/// With <see cref="flagId"/> the door stays open for good once opened, also after saving.
/// </summary>
public class Door : MonoBehaviour, ISignalReceiver, IInteractable
{
    public enum Requirement
    {
        AllInputs,
        AnyInput,
    }

    [Tooltip("Unique id (e.g. 'L01_Door'). When set the door stays open once opened (saved).")]
    [SerializeField] private string flagId;
    [SerializeField] private Requirement requirement = Requirement.AllInputs;
    [Tooltip("Key item that opens it (e.g. Chìa Khoá Cổ). Leave empty for signal-only doors.")]
    [SerializeField] private ItemData key;
    [SerializeField] private bool consumeKey = true;
    [SerializeField] private Sprite closedSprite;
    [Tooltip("Leave empty to hide the renderer while open.")]
    [SerializeField] private Sprite openSprite;
    [Tooltip("Turned on while the door is open (e.g. the RoomTransition behind it).")]
    [SerializeField] private List<GameObject> activateWhenOpen = new List<GameObject>();
    [TextArea(1, 3)]
    [SerializeField] private string lockedText = "* Cánh cửa đá đóng chặt.";

    private readonly HashSet<SignalSource> inputs = new HashSet<SignalSource>();
    private readonly HashSet<SignalSource> onInputs = new HashSet<SignalSource>();
    private Collider2D[] colliders;
    private SpriteRenderer sr;
    private bool started;

    public bool IsOpen { get; private set; }

    private bool Latched => !string.IsNullOrEmpty(flagId);

    private void Awake()
    {
        colliders = GetComponents<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        if (closedSprite == null && sr != null) closedSprite = sr.sprite;
    }

    private void Start()
    {
        Apply(GameState.HasFlag(flagId) || InputsSatisfied()); // silent: restoring the saved state
        started = true;
    }

    public void Register(SignalSource source) => inputs.Add(source);

    public void OnSignal(SignalSource source, bool on)
    {
        if (on) onInputs.Add(source);
        else onInputs.Remove(source);
        if (!started) return;
        if (IsOpen && Latched) return;
        Apply(InputsSatisfied());
    }

    public void Interact(PlayerController player)
    {
        if (IsOpen) return;
        if (key != null && GameState.Inventory.Contains(key))
        {
            if (consumeKey) GameState.Inventory.Remove(key);
            Apply(true);
            DialogueRunner.Instance.Play(new[] { $"* Bạn dùng {key.displayName}.\n* Cánh cửa mở ra." });
            return;
        }
        if (!string.IsNullOrEmpty(lockedText)) DialogueRunner.Instance.Play(new[] { lockedText });
    }

    private bool InputsSatisfied()
    {
        if (inputs.Count == 0) return false;
        return requirement == Requirement.AllInputs ? onInputs.Count == inputs.Count : onInputs.Count > 0;
    }

    private void Apply(bool open)
    {
        if (open && !IsOpen && started) AudioManager.Play(Sfx.Door);
        IsOpen = open;
        if (open && Latched) GameState.SetFlag(flagId);

        foreach (var c in colliders) c.enabled = !open;
        if (sr != null)
        {
            var sprite = open ? openSprite : closedSprite;
            sr.enabled = sprite != null;
            if (sprite != null) sr.sprite = sprite;
        }
        foreach (var go in activateWhenOpen)
        {
            if (go != null) go.SetActive(open);
        }
    }
}
