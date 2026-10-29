using UnityEngine;

/// <summary>
/// One-tile chasm (GDD L7 "tạo cầu qua vực"): solid for the player, but a
/// <see cref="PushableBlock"/> pushed into it drops in and fills it, turning it into floor.
/// With <see cref="flagId"/> the filled state is saved (the block that filled it stays gone).
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class Pit : MonoBehaviour
{
    [Tooltip("Unique id (e.g. 'L07_Pit1') so the bridge stays after a save.")]
    [SerializeField] private string flagId;
    [SerializeField] private Sprite filledSprite;

    private BoxCollider2D box;
    private SpriteRenderer sr;

    public bool IsFilled { get; private set; }

    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (GameState.HasFlag(flagId)) Fill();
    }

    public void Fill()
    {
        IsFilled = true;
        GameState.SetFlag(flagId);
        box.enabled = false;
        if (sr != null)
        {
            sr.enabled = filledSprite != null;
            if (filledSprite != null) sr.sprite = filledSprite;
        }
    }

    /// <summary>The unfilled pit under <paramref name="point"/>, if any.</summary>
    public static Pit At(Vector2 point)
    {
        foreach (var c in Physics2D.OverlapPointAll(point))
        {
            if (c.TryGetComponent(out Pit pit) && !pit.IsFilled) return pit;
        }
        return null;
    }
}
