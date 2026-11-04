using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// FIGHT timing bar: a target fills the bullet board and a bar slides across it. Press Z
/// (Confirm) as close to the center as possible. Result: damage multiplier (≈0 at the edges,
/// 2 near the center, 2.2 dead center) or null if the bar left the board (MISS).
/// </summary>
public class FightMinigame : MonoBehaviour
{
    public const float PerfectZone = 0.04f;

    [SerializeField] private float barSpeed = 200f;

    private SpriteRenderer[] targetBands;
    private SpriteRenderer bar;

    public void Build()
    {
        // Nested bands = placeholder target art (darker outside, bright center line).
        var colors = new[] { new Color(0.15f, 0.35f, 0.15f), new Color(0.25f, 0.6f, 0.25f), new Color(0.6f, 0.9f, 0.6f), Color.white };
        targetBands = new SpriteRenderer[colors.Length];
        for (int i = 0; i < colors.Length; i++)
        {
            targetBands[i] = BattleSprites.CreateRenderer($"Target{i}", transform, BattleSprites.Square, colors[i], 6 + i);
        }
        bar = BattleSprites.CreateRenderer("Bar", transform, BattleSprites.Square, Color.white, 12);
        SetVisible(false);
    }

    public IEnumerator Play(Rect inner, Action<float?> result)
    {
        var c = inner.center;
        float halfW = inner.width * 0.5f - 4f;
        float h = inner.height - 12f;
        float[] widths = { halfW * 2f, halfW * 1.2f, halfW * 0.4f, 2f };
        for (int i = 0; i < targetBands.Length; i++)
        {
            float bandH = i == targetBands.Length - 1 ? h : h * (1f - i * 0.15f);
            Place(targetBands[i], c, new Vector2(widths[i], bandH));
        }
        SetVisible(true);
        yield return null; // ignore the Z that chose the enemy

        float x = -halfW;
        float? multiplier = null;
        while (x <= halfW)
        {
            Place(bar, c + new Vector2(x, 0f), new Vector2(4f, h + 6f));
            if (BattleInput.ConfirmPressed)
            {
                float d = Mathf.Abs(x) / halfW;
                multiplier = d <= PerfectZone ? 2.2f : 2f * (1f - d);
                AudioManager.Play(Sfx.Slash);
                break;
            }
            x += barSpeed * Time.deltaTime;
            yield return null;
        }

        // Blink the bar where it stopped.
        for (int i = 0; i < 6 && multiplier != null; i++)
        {
            bar.color = i % 2 == 0 ? Color.black : Color.white;
            yield return new WaitForSeconds(0.06f);
        }
        bar.color = Color.white;

        SetVisible(false);
        result(multiplier);
    }

    private void SetVisible(bool visible)
    {
        foreach (var b in targetBands) b.enabled = visible;
        bar.enabled = visible;
    }

    private static void Place(SpriteRenderer sr, Vector2 centerPx, Vector2 sizePx)
    {
        sr.transform.localPosition = BattleSprites.Px(Mathf.Round(centerPx.x), Mathf.Round(centerPx.y));
        sr.transform.localScale = new Vector3(sizePx.x / BattleSprites.PPU, sizePx.y / BattleSprites.PPU, 1f);
    }
}
