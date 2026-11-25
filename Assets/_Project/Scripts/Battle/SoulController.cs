using System.Collections;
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
    private float flashUntil;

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
        sr.sprite = BattleSprites.Heart;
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

    /// <summary>Game Over, step 1: the heart cracks in place.</summary>
    public void Crack()
    {
        Controllable = false;
        invincibleUntil = 0f;
        sr.sprite = BattleSprites.BrokenHeart;
        sr.color = Color.red;
    }

    /// <summary>Game Over, step 2: the heart bursts into shards that fall off screen.</summary>
    public IEnumerator Shatter(float duration = 1.4f)
    {
        Hide();
        const int count = 6;
        const float gravity = 160f; // px / s²
        var shards = new Transform[count];
        var velocity = new Vector2[count];
        var position = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            var shard = BattleSprites.CreateRenderer("Shard", transform.parent, BattleSprites.Square, Color.red, 30);
            shard.transform.localScale = Vector3.one * (3f / BattleSprites.PPU);
            shards[i] = shard.transform;
            position[i] = Position + new Vector2((i % 3 - 1) * 3f, (i / 3) * 3f - 1f);
            velocity[i] = new Vector2(Random.Range(-45f, 45f), Random.Range(30f, 80f));
        }

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            for (int i = 0; i < count; i++)
            {
                velocity[i].y -= gravity * Time.deltaTime;
                position[i] += velocity[i] * Time.deltaTime;
                shards[i].localPosition = BattleSprites.Px(Mathf.Round(position[i].x), Mathf.Round(position[i].y));
            }
            yield return null;
        }
        foreach (var s in shards) Destroy(s.gameObject);
    }

    /// <summary>Starts the invincibility window. Returns false if already invincible.</summary>
    public bool TryHit()
    {
        if (IsInvincible) return false;
        invincibleUntil = Time.time + invincibleTime;
        return true;
    }

    /// <summary>Flashes the heart white on a hit (unscaled time, so it also runs while paused).</summary>
    public void Flash(float duration = 0.12f)
    {
        flashUntil = Time.unscaledTime + duration;
    }

    private void Update()
    {
        if (sr == null || !sr.enabled) return;

        if (Time.unscaledTime < flashUntil)
        {
            sr.color = Color.white;
        }
        else
        {
            // Blink while invincible.
            sr.color = IsInvincible && Mathf.FloorToInt(Time.time * 12f) % 2 == 0 ? new Color(1f, 0f, 0f, 0.3f) : Color.red;
        }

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
