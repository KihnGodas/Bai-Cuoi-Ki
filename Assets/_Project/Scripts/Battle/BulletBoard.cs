using System.Collections;
using UnityEngine;

/// <summary>
/// The white-bordered black box of the battle screen. Shows text during the player's turn and
/// becomes the arena (resized) during the enemy's turn. Bullets are only visible inside it
/// (SpriteMask). Sizes are in screen pixels; the center stays fixed.
/// </summary>
public class BulletBoard : MonoBehaviour
{
    public const float Border = 3f;

    private SpriteRenderer border;
    private SpriteRenderer fill;
    private SpriteMask mask;
    private Vector2 center;
    private Coroutine flashRoutine;

    /// <summary>Inner size in pixels (inside the border).</summary>
    public Vector2 Size { get; private set; }

    /// <summary>Inner area in local pixels, relative to the battle root.</summary>
    public Rect Inner => new Rect(center - Size * 0.5f, Size);

    public void Build(Vector2 centerPx, Vector2 sizePx)
    {
        center = centerPx;
        transform.localPosition = BattleSprites.Px(center.x, center.y);

        border = BattleSprites.CreateRenderer("Border", transform, BattleSprites.Square, Color.white, 0);
        fill = BattleSprites.CreateRenderer("Fill", transform, BattleSprites.Square, Color.black, 1);

        var maskGo = new GameObject("BulletMask", typeof(SpriteMask));
        maskGo.transform.SetParent(transform, false);
        mask = maskGo.GetComponent<SpriteMask>();
        mask.sprite = BattleSprites.Square;

        SetSize(sizePx);
    }

    public void SetSize(Vector2 sizePx)
    {
        Size = sizePx;
        var inner = new Vector3(sizePx.x / BattleSprites.PPU, sizePx.y / BattleSprites.PPU, 1f);
        var outer = new Vector3((sizePx.x + Border * 2f) / BattleSprites.PPU, (sizePx.y + Border * 2f) / BattleSprites.PPU, 1f);
        border.transform.localScale = outer;
        fill.transform.localScale = inner;
        mask.transform.localScale = inner;
    }

    public IEnumerator ResizeTo(Vector2 sizePx, float duration = 0.25f)
    {
        var start = Size;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            var s = Vector2.Lerp(start, sizePx, Mathf.SmoothStep(0f, 1f, t / duration));
            SetSize(new Vector2(Mathf.Round(s.x), Mathf.Round(s.y)));
            yield return null;
        }
        SetSize(sizePx);
    }

    public IEnumerator Shake(float duration = 0.2f, float strengthPx = 2f)
    {
        var basePos = BattleSprites.Px(center.x, center.y);
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            transform.localPosition = basePos + BattleSprites.Px(Random.Range(-1, 2) * strengthPx, Random.Range(-1, 2) * strengthPx);
            yield return null;
        }
        transform.localPosition = basePos;
    }

    /// <summary>Flashes the white border (hit feedback). Uses unscaled time so it also finishes while paused.</summary>
    public void Flash(Color color, float duration = 0.18f)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine(color, duration));
    }

    private IEnumerator FlashRoutine(Color color, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            border.color = Color.Lerp(color, Color.white, t / duration);
            yield return null;
        }
        border.color = Color.white;
        flashRoutine = null;
    }
}
