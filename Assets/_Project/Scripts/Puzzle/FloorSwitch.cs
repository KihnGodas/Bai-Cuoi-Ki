using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pressure plate on the floor. Pressed by the player or a <see cref="PushableBlock"/>.
///   Hold: on while something stands on it (a block left on it keeps it pressed).
///   Once: stays on after the first press; with a <see cref="flagId"/> it stays on after saving.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class FloorSwitch : SignalSource
{
    public enum Mode
    {
        Hold,
        Once,
    }

    [SerializeField] private Mode mode = Mode.Hold;
    [Tooltip("Once mode only: unique id (e.g. 'L01_Switch') so the switch stays pressed after a save.")]
    [SerializeField] private string flagId;
    [Tooltip("Hold mode only: blocks press it, the player does not (puzzle needs a block).")]
    [SerializeField] private bool blocksOnly;
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite downSprite;

    private readonly HashSet<Rigidbody2D> weights = new HashSet<Rigidbody2D>();
    private SpriteRenderer sr;

    protected override void Awake()
    {
        base.Awake();
        GetComponent<BoxCollider2D>().isTrigger = true;
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (mode == Mode.Once && GameState.HasFlag(flagId)) SetOn(true);
        Refresh();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsWeight(other)) return;
        if (weights.Add(other.attachedRigidbody) && weights.Count == 1) AudioManager.Play(Sfx.Click);
        if (mode == Mode.Once) GameState.SetFlag(flagId);
        SetOn(true);
        Refresh();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.attachedRigidbody == null || !weights.Remove(other.attachedRigidbody)) return;
        if (mode == Mode.Hold && weights.Count == 0) SetOn(false);
        Refresh();
    }

    private bool IsWeight(Collider2D other)
    {
        var rb = other.attachedRigidbody;
        if (rb == null) return false;
        if (rb.TryGetComponent<PushableBlock>(out _)) return true;
        return !blocksOnly && rb.TryGetComponent<PlayerController>(out _);
    }

    private void Refresh()
    {
        if (sr == null) return;
        var sprite = IsOn || weights.Count > 0 ? downSprite : upSprite;
        if (sprite != null) sr.sprite = sprite;
    }
}
