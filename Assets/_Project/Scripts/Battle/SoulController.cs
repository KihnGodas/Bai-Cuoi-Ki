using UnityEngine;

/// <summary>
/// The red heart. In the defense phase it moves freely (4/8 directions) inside the bullet board;
/// holding X moves at half speed. After a hit it is invincible for a moment and blinks.
/// Outside the defense phase it doubles as the menu cursor.
/// </summary>
public class SoulController : MonoBehaviour
{
    public const float HitRadius = 3f;
    private const float HalfSize = 4f;

    [SerializeField] private float speed = 70f;
    [SerializeField] private float invincibleTime = 1f;

    private SpriteRenderer sr;
    private BulletBoard board;
    private float invincibleUntil;

    /// <summary>Position in local pixels (relative to the battle root).</summary>
    public Vector2 Position { get; private set; }
    public bool Controllable { get; set; }
    public bool IsMoving { get; private set; }
    public bool IsInvincible => Time.time < invincibleUntil;

    public void Build(BulletBoard bulletBoard)
    {
        board = bulletBoard;
        sr = BattleSprites.CreateRenderer("Heart", transform, BattleSprites.Heart, Color.red, 30);
        Hide();
    }

    public void Show(Vector2 positionPx)
    {
        SetPosition(positionPx);
        sr.enabled = true;
        sr.color = Color.red;
    }

    public void Hide()
    {
        sr.enabled = false;
        Controllable = false;
        IsMoving = false;
    }

    public void SetPosition(Vector2 px)
    {
        Position = px;
        transform.localPosition = BattleSprites.Px(Mathf.Round(px.x), Mathf.Round(px.y));
    }

    /// <summary>Starts the invincibility window. Returns false if already invincible.</summary>
    public bool TryHit()
    {
        if (IsInvincible) return false;
        invincibleUntil = Time.time + invincibleTime;
        return true;
    }

    private void Update()
    {
        if (sr == null || !sr.enabled) return;

        // Blink while invincible.
        sr.color = IsInvincible && Mathf.FloorToInt(Time.time * 12f) % 2 == 0 ? new Color(1f, 0f, 0f, 0.3f) : Color.red;

        if (!Controllable)
        {
            IsMoving = false;
            return;
        }

        var input = BattleInput.Move;
        var dir = new Vector2(Mathf.Abs(input.x) > 0.3f ? Mathf.Sign(input.x) : 0f, Mathf.Abs(input.y) > 0.3f ? Mathf.Sign(input.y) : 0f);
        float s = speed * (BattleInput.CancelHeld ? 0.5f : 1f);

        var inner = board.Inner;
        var p = Position + dir * s * Time.deltaTime;
        p.x = Mathf.Clamp(p.x, inner.xMin + HalfSize, inner.xMax - HalfSize);
        p.y = Mathf.Clamp(p.y, inner.yMin + HalfSize, inner.yMax - HalfSize);

        IsMoving = (p - Position).sqrMagnitude > 0.0001f;
        Position = p;
        transform.localPosition = BattleSprites.Px(Mathf.Round(p.x), Mathf.Round(p.y));
    }
}
