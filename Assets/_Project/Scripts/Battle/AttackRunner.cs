using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays <see cref="AttackPattern"/>s during the defense phase: spawns bullets per wave, moves
/// them, hides them outside the board (mask) and reports hits on the soul.
/// Bullets are plain objects with pooled SpriteRenderers — no physics.
/// </summary>
public class AttackRunner : MonoBehaviour
{
    private class Bullet
    {
        public SpriteRenderer renderer;
        public BulletColor color;
        public float radius;
        public int damage;
        public float age;
        /// <summary>Position (local px) as a function of age.</summary>
        public Func<float, Vector2> path;
        public Vector2 position;
        public bool dead;
    }

    private static readonly Color BlueColor = new Color(0.2f, 0.75f, 1f);
    private const float Margin = 30f;

    private readonly List<Bullet> bullets = new List<Bullet>();
    private readonly Stack<SpriteRenderer> pool = new Stack<SpriteRenderer>();
    private BulletBoard board;
    private SoulController soul;
    private Func<int, bool> onHit;
    private bool stopRequested;

    public void Build(BulletBoard bulletBoard, SoulController soulController)
    {
        board = bulletBoard;
        soul = soulController;
    }

    /// <summary>
    /// Runs the patterns together until the longest one ends. <paramref name="hit"/> receives the
    /// bullet damage and returns false if the hit should be ignored (e.g. tutorial auto-miss).
    /// </summary>
    public IEnumerator Run(IList<(AttackPattern pattern, int damage)> patterns, Func<int, bool> hit)
    {
        onHit = hit;
        stopRequested = false;
        float duration = 0f;
        var waves = new List<Coroutine>();
        foreach (var (pattern, damage) in patterns)
        {
            duration = Mathf.Max(duration, pattern.duration);
            foreach (var wave in pattern.waves) waves.Add(StartCoroutine(WaveRoutine(wave, damage)));
        }

        for (float t = 0f; t < duration && !stopRequested; t += Time.deltaTime)
        {
            Tick(Time.deltaTime);
            yield return null;
        }

        foreach (var w in waves) StopCoroutine(w);
        Clear();
    }

    /// <summary>Ends the running attack at the end of this frame (e.g. the player died).</summary>
    public void Stop() => stopRequested = true;

    public void Clear()
    {
        foreach (var b in bullets) Release(b.renderer);
        bullets.Clear();
    }

    private void Tick(float dt)
    {
        var inner = board.Inner;
        var bounds = new Rect(inner.xMin - Margin, inner.yMin - Margin, inner.width + Margin * 2f, inner.height + Margin * 2f);

        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            var b = bullets[i];
            b.age += dt;
            b.position = b.path(b.age);
            b.renderer.transform.localPosition = BattleSprites.Px(Mathf.Round(b.position.x), Mathf.Round(b.position.y));

            if (b.dead || b.age > 20f || (b.age > 0.5f && !bounds.Contains(b.position)))
            {
                Release(b.renderer);
                bullets.RemoveAt(i);
                continue;
            }

            if (!soul.Controllable || soul.IsInvincible) continue;
            if (b.color == BulletColor.Blue && !soul.IsMoving) continue;
            float r = b.radius + SoulController.HitRadius;
            if ((b.position - soul.Position).sqrMagnitude < r * r && onHit(b.damage))
            {
                soul.TryHit();
            }
        }
    }

    private IEnumerator WaveRoutine(AttackPattern.Wave wave, int damage)
    {
        if (wave.startTime > 0f) yield return new WaitForSeconds(wave.startTime);
        for (int i = 0; i < wave.count; i++)
        {
            Spawn(wave, i, damage);
            if (wave.interval > 0f) yield return new WaitForSeconds(wave.interval);
        }
    }

    private void Spawn(AttackPattern.Wave w, int index, int damage)
    {
        var r = board.Inner;
        bool fromLeft = w.alternateSides ? index % 2 == 0 : UnityEngine.Random.value < 0.5f;
        float dir = fromLeft ? 1f : -1f;

        switch (w.shape)
        {
            case WaveShape.Rain:
            {
                var start = new Vector2(UnityEngine.Random.Range(r.xMin + w.size, r.xMax - w.size), r.yMax + w.size + 4f);
                Add(w, damage, t => start + Vector2.down * (w.speed * t));
                break;
            }
            case WaveShape.Horizontal:
            {
                var start = new Vector2(fromLeft ? r.xMin - w.size - 4f : r.xMax + w.size + 4f,
                    UnityEngine.Random.Range(r.yMin + w.size, r.yMax - w.size));
                Add(w, damage, t => start + Vector2.right * (dir * w.speed * t));
                break;
            }
            case WaveShape.Sine:
            {
                var start = new Vector2(fromLeft ? r.xMin - w.size - 4f : r.xMax + w.size + 4f,
                    UnityEngine.Random.Range(r.yMin + w.amplitude, r.yMax - w.amplitude));
                float phase = UnityEngine.Random.value * Mathf.PI * 2f;
                Add(w, damage, t => start + new Vector2(dir * w.speed * t,
                    w.amplitude * Mathf.Sin(phase + t * w.frequency * Mathf.PI * 2f)));
                break;
            }
            case WaveShape.ShrinkingRing:
            {
                var c = soul.Position;
                int n = Mathf.Max(1, w.bulletsPerSpawn);
                float baseAngle = UnityEngine.Random.value * 360f;
                for (int k = 0; k < n; k++)
                {
                    float a0 = baseAngle + k * 360f / n;
                    Bullet b = null;
                    b = Add(w, damage, t =>
                    {
                        float radius = w.amplitude - w.speed * t;
                        if (radius <= 0f && b != null) b.dead = true;
                        float a = (a0 + w.frequency * t) * Mathf.Deg2Rad;
                        return c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Max(0f, radius);
                    });
                }
                break;
            }
            case WaveShape.SweepHorizontal:
            case WaveShape.SweepVertical:
            {
                bool vertical = w.shape == WaveShape.SweepVertical;
                float spacing = w.size * 2.5f;
                float lineMin = vertical ? r.xMin : r.yMin;
                float lineMax = vertical ? r.xMax : r.yMax;
                float gap = Mathf.Min(w.amplitude, lineMax - lineMin - spacing);
                float gapStart = UnityEngine.Random.Range(lineMin, lineMax - gap);
                // fromLeft → sweeps left→right (or top→bottom for vertical).
                float startAxis = vertical
                    ? (fromLeft ? r.yMax + w.size + 4f : r.yMin - w.size - 4f)
                    : (fromLeft ? r.xMin - w.size - 4f : r.xMax + w.size + 4f);
                float move = vertical ? -dir : dir;

                for (float p = lineMin + w.size; p <= lineMax - w.size; p += spacing)
                {
                    if (p > gapStart && p < gapStart + gap) continue;
                    var start = vertical ? new Vector2(p, startAxis) : new Vector2(startAxis, p);
                    var velocity = (vertical ? Vector2.up : Vector2.right) * (move * w.speed);
                    Add(w, damage, t => start + velocity * t);
                }
                break;
            }
        }
    }

    private Bullet Add(AttackPattern.Wave w, int damage, Func<float, Vector2> path)
    {
        var b = new Bullet
        {
            renderer = Get(),
            color = w.color,
            radius = w.size,
            damage = damage,
            path = path,
        };
        b.renderer.color = w.color == BulletColor.Blue ? BlueColor : Color.white;
        float scale = w.size * 2f / 8f; // Circle sprite is 8 px wide
        b.renderer.transform.localScale = new Vector3(scale, scale, 1f);
        b.position = path(0f);
        b.renderer.transform.localPosition = BattleSprites.Px(b.position.x, b.position.y);
        bullets.Add(b);
        return b;
    }

    private SpriteRenderer Get()
    {
        if (pool.Count > 0)
        {
            var sr = pool.Pop();
            sr.gameObject.SetActive(true);
            return sr;
        }
        var r = BattleSprites.CreateRenderer("Bullet", transform, BattleSprites.Circle, Color.white, 5);
        r.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        return r;
    }

    private void Release(SpriteRenderer sr)
    {
        sr.gameObject.SetActive(false);
        pool.Push(sr);
    }
}
