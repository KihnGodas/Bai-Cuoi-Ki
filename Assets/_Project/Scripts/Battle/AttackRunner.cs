using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays <see cref="AttackPattern"/>s during the defense phase: spawns bullets per wave, moves
/// them, hides them outside the board (mask) and reports hits on the soul.
/// Bullets are plain pooled objects (renderer included) with their motion stored as numbers, so a
/// battle allocates nothing per bullet (no closures) and causes no garbage-collection hitches.
/// </summary>
public class AttackRunner : MonoBehaviour
{
    private enum Motion
    {
        /// <summary>start + velocity · t</summary>
        Linear,
        /// <summary>Linear along x, plus amplitude · sin(phase + t · frequency) on y.</summary>
        Sine,
        /// <summary>Around center: radius = amplitude − speed · t, angle = angle0 + spin · t.</summary>
        Ring,
    }

    private class Bullet
    {
        public SpriteRenderer renderer;
        public BulletColor color;
        public float radius;
        public int damage;
        public float age;
        public Vector2 position;
        public bool dead;

        public Motion motion;
        public Vector2 start, velocity;
        public float amplitude, frequency, phase, speed, angle0;

        /// <summary>Position (local px) at <paramref name="t"/> seconds of age.</summary>
        public Vector2 PositionAt(float t)
        {
            switch (motion)
            {
                case Motion.Sine:
                    return start + new Vector2(velocity.x * t, amplitude * Mathf.Sin(phase + t * frequency * Mathf.PI * 2f));
                case Motion.Ring:
                    float r = amplitude - speed * t;
                    if (r <= 0f) dead = true;
                    float a = (angle0 + frequency * t) * Mathf.Deg2Rad;
                    return start + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Max(0f, r);
                default:
                    return start + velocity * t;
            }
        }
    }

    private static readonly Color BlueColor = new Color(0.2f, 0.75f, 1f);
    private const float Margin = 30f;

    private readonly List<Bullet> bullets = new List<Bullet>();
    private readonly Stack<Bullet> pool = new Stack<Bullet>();
    private readonly List<Coroutine> waves = new List<Coroutine>();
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
        waves.Clear();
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
        foreach (var b in bullets) Release(b);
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
            b.position = b.PositionAt(b.age);
            b.renderer.transform.localPosition = BattleSprites.Px(Mathf.Round(b.position.x), Mathf.Round(b.position.y));

            if (b.dead || b.age > 20f || (b.age > 0.5f && !bounds.Contains(b.position)))
            {
                Release(b);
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
        var wait = wave.interval > 0f ? new WaitForSeconds(wave.interval) : null; // reused for every spawn
        for (int i = 0; i < wave.count; i++)
        {
            Spawn(wave, i, damage);
            if (wait != null) yield return wait;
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
                Add(w, damage, Motion.Linear, start, Vector2.down * w.speed);
                break;
            }
            case WaveShape.Horizontal:
            {
                var start = new Vector2(fromLeft ? r.xMin - w.size - 4f : r.xMax + w.size + 4f,
                    UnityEngine.Random.Range(r.yMin + w.size, r.yMax - w.size));
                Add(w, damage, Motion.Linear, start, Vector2.right * (dir * w.speed));
                break;
            }
            case WaveShape.Sine:
            {
                var start = new Vector2(fromLeft ? r.xMin - w.size - 4f : r.xMax + w.size + 4f,
                    UnityEngine.Random.Range(r.yMin + w.amplitude, r.yMax - w.amplitude));
                var b = Add(w, damage, Motion.Sine, start, new Vector2(dir * w.speed, 0f));
                b.amplitude = w.amplitude;
                b.frequency = w.frequency;
                b.phase = UnityEngine.Random.value * Mathf.PI * 2f;
                b.position = b.PositionAt(0f);
                break;
            }
            case WaveShape.ShrinkingRing:
            {
                var c = soul.Position;
                int n = Mathf.Max(1, w.bulletsPerSpawn);
                float baseAngle = UnityEngine.Random.value * 360f;
                for (int k = 0; k < n; k++)
                {
                    var b = Add(w, damage, Motion.Ring, c, Vector2.zero);
                    b.amplitude = w.amplitude;
                    b.speed = w.speed;
                    b.frequency = w.frequency;
                    b.angle0 = baseAngle + k * 360f / n;
                    b.position = b.PositionAt(0f);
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
                    Add(w, damage, Motion.Linear, start, velocity);
                }
                break;
            }
        }
    }

    /// <summary>Takes a pooled bullet. Extra motion fields (sine / ring) are set by the caller.</summary>
    private Bullet Add(AttackPattern.Wave w, int damage, Motion motion, Vector2 start, Vector2 velocity)
    {
        var b = Get();
        b.color = w.color;
        b.radius = w.size;
        b.damage = damage;
        b.age = 0f;
        b.dead = false;
        b.motion = motion;
        b.start = start;
        b.velocity = velocity;
        b.renderer.color = w.color == BulletColor.Blue ? BlueColor : Color.white;
        float scale = w.size * 2f / 8f; // Circle sprite is 8 px wide
        b.renderer.transform.localScale = new Vector3(scale, scale, 1f);
        b.position = b.PositionAt(0f);
        b.renderer.transform.localPosition = BattleSprites.Px(b.position.x, b.position.y);
        bullets.Add(b);
        return b;
    }

    private Bullet Get()
    {
        if (pool.Count > 0)
        {
            var b = pool.Pop();
            b.renderer.gameObject.SetActive(true);
            return b;
        }
        var r = BattleSprites.CreateRenderer("Bullet", transform, BattleSprites.Circle, Color.white, 5);
        r.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        return new Bullet { renderer = r };
    }

    private void Release(Bullet b)
    {
        b.renderer.gameObject.SetActive(false);
        pool.Push(b);
    }
}
