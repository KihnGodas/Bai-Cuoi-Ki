using System.Collections;
using UnityEngine;

public enum EnemyState
{
    Active,
    Killed,
    Spared,
    Fled,
}

/// <summary>Run-time state and visuals of one enemy in the current battle.</summary>
public class BattleEnemy : MonoBehaviour
{
    private static readonly Vector2 PlaceholderSize = new Vector2(40f, 50f);
    private const float HpBarWidth = 60f;

    private SpriteRenderer body;
    private SpriteLoopAnimator idle;
    private SpriteRenderer hpBack;
    private SpriteRenderer hpFill;
    private Vector2 basePx;

    public EnemyData Data { get; private set; }
    public int HP { get; private set; }
    public int Mercy { get; private set; }
    public EnemyState State { get; private set; } = EnemyState.Active;
    /// <summary>Name of the last mercy ACT used (for ACT chains). Cleared by FIGHT.</summary>
    public string LastAct { get; set; }
    /// <summary>Got mercy this turn (used by <see cref="EnemyData.requireConsecutiveActs"/>).</summary>
    public bool GotMercyThisTurn { get; set; }
    public int AttackIndex { get; set; }
    /// <summary>An ally was killed: attacks with <see cref="EnemyData.panicAttacks"/>.</summary>
    public bool Panicked { get; set; }

    public bool IsActive => State == EnemyState.Active;
    public bool CanSpare => IsActive && Mercy >= Data.mercyToSpare;
    /// <summary>Top-center of the sprite in local pixels (for damage numbers / speech).</summary>
    public Vector2 TopPx { get; private set; }
    public Vector2 BasePx => basePx;

    public void Build(EnemyData data, Vector2 bottomCenterPx)
    {
        Data = data;
        HP = data.maxHP;
        basePx = bottomCenterPx;
        transform.localPosition = BattleSprites.Px(basePx.x, basePx.y);

        if (data.sprite != null)
        {
            body = BattleSprites.CreateRenderer("Body", transform, data.sprite, Color.white, 2);
            var size = data.sprite.bounds.size * BattleSprites.PPU;
            body.transform.localPosition = new Vector3(0f, -data.sprite.bounds.min.y, 0f); // bottom at basePx
            TopPx = basePx + new Vector2(0f, size.y);

            // Idle loop on the Body child: its bob never fights the hit shake, which moves this root.
            if (data.idleFrames != null && data.idleFrames.Length > 0)
            {
                idle = body.gameObject.AddComponent<SpriteLoopAnimator>();
                idle.Configure(body, data.idleFrames, data.idleFps, data.idleBobPx, data.idleBobPeriod);
            }
        }
        else
        {
            body = BattleSprites.CreateRenderer("Body", transform, BattleSprites.Square, data.placeholderColor, 2);
            body.transform.localScale = new Vector3(PlaceholderSize.x / BattleSprites.PPU, PlaceholderSize.y / BattleSprites.PPU, 1f);
            body.transform.localPosition = BattleSprites.Px(0f, PlaceholderSize.y * 0.5f);
            TopPx = basePx + new Vector2(0f, PlaceholderSize.y);
        }

        hpBack = BattleSprites.CreateRenderer("HpBack", transform, BattleSprites.Square, new Color(0.5f, 0.5f, 0.5f), 3);
        hpFill = BattleSprites.CreateRenderer("HpFill", transform, BattleSprites.Square, new Color(0.2f, 0.9f, 0.2f), 4);
        hpBack.transform.localScale = new Vector3(HpBarWidth / BattleSprites.PPU, 6f / BattleSprites.PPU, 1f);
        hpBack.transform.localPosition = BattleSprites.Px(0f, -8f);
        SetHpBarVisible(false);
    }

    public void AddMercy(int amount) => Mercy = Mathf.Max(0, Mercy + amount);

    public void ResetMercy() => Mercy = 0;

    /// <summary>Applies damage. Returns true if the enemy died.</summary>
    public bool TakeDamage(int amount)
    {
        HP = Mathf.Max(0, HP - amount);
        if (HP == 0) State = EnemyState.Killed;
        return HP == 0;
    }

    public void MarkSpared() => State = EnemyState.Spared;

    public void MarkFled() => State = EnemyState.Fled;

    public IEnumerator HitRoutine(int oldHp)
    {
        SetHpBarVisible(true);
        float from = (float)oldHp / Data.maxHP;
        float to = (float)HP / Data.maxHP;
        for (float t = 0f; t < 0.6f; t += Time.deltaTime)
        {
            float k = t / 0.6f;
            SetHpFill(Mathf.Lerp(from, to, Mathf.Clamp01(k * 2f)));
            float shake = (1f - k) * 4f * (Mathf.FloorToInt(t * 30f) % 2 == 0 ? 1f : -1f);
            transform.localPosition = BattleSprites.Px(basePx.x + Mathf.Round(shake), basePx.y);
            yield return null;
        }
        transform.localPosition = BattleSprites.Px(basePx.x, basePx.y);
        yield return new WaitForSeconds(0.3f);
        SetHpBarVisible(false);
    }

    /// <summary>Killed: fades to dust. Spared: turns translucent. Fled: slides away.</summary>
    public IEnumerator ExitRoutine()
    {
        // Back to the still pose and rest position before fading / sliding away.
        if (idle != null) idle.enabled = false;
        var c = body.color;
        switch (State)
        {
            case EnemyState.Spared:
                body.color = new Color(c.r, c.g, c.b, 0.4f);
                yield return new WaitForSeconds(0.3f);
                break;
            case EnemyState.Killed:
                for (float t = 0f; t < 0.8f; t += Time.deltaTime)
                {
                    body.color = new Color(c.r, c.g, c.b, 1f - t / 0.8f);
                    body.transform.localPosition += Vector3.up * (Time.deltaTime * 0.3f);
                    yield return null;
                }
                body.enabled = false;
                break;
            case EnemyState.Fled:
                for (float t = 0f; t < 0.5f; t += Time.deltaTime)
                {
                    transform.localPosition = BattleSprites.Px(basePx.x + t * 400f, basePx.y);
                    yield return null;
                }
                body.enabled = false;
                break;
        }
    }

    private void SetHpBarVisible(bool visible)
    {
        hpBack.enabled = visible;
        hpFill.enabled = visible;
        SetHpFill((float)HP / Data.maxHP);
    }

    private void SetHpFill(float ratio)
    {
        float w = HpBarWidth * Mathf.Clamp01(ratio);
        hpFill.transform.localScale = new Vector3(w / BattleSprites.PPU, 6f / BattleSprites.PPU, 1f);
        hpFill.transform.localPosition = BattleSprites.Px(-HpBarWidth * 0.5f + w * 0.5f, -8f);
    }
}
