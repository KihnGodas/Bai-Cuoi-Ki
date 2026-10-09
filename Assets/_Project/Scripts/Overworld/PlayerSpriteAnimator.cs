using UnityEngine;

/// <summary>
/// Frame-by-frame walk animation for the 4 facing directions. Frame 0 of each direction is the
/// idle pose; while moving, all frames loop at <see cref="framesPerSecond"/>.
/// Kept as plain sprite arrays instead of an Animator: the overworld sprite only ever needs
/// "idle / walk × 4 directions".
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerSpriteAnimator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float framesPerSecond = 6f;
    [SerializeField] private Sprite[] down;
    [SerializeField] private Sprite[] up;
    [SerializeField] private Sprite[] left;
    [SerializeField] private Sprite[] right;

    private PlayerController player;
    private float timer;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        var frames = FramesFor(player.Facing);
        if (frames == null || frames.Length == 0) return;

        if (player.IsMoving)
        {
            // Start on frame 1 so the first step is visible immediately.
            timer += Time.deltaTime;
            int index = (1 + (int)(timer * framesPerSecond)) % frames.Length;
            spriteRenderer.sprite = frames[index];
        }
        else
        {
            timer = 0f;
            spriteRenderer.sprite = frames[0];
        }
    }

    private Sprite[] FramesFor(Vector2Int facing)
    {
        if (facing.y > 0) return up;
        if (facing.x < 0) return left;
        if (facing.x > 0) return right;
        return down;
    }
}
