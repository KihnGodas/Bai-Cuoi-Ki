using System.Collections;
using UnityEngine;

/// <summary>
/// Shakes a transform around its resting position (battle screen shake). Offsets are snapped to
/// whole pixels so the Pixel Perfect Camera stays crisp. Uses unscaled time, so a shake still
/// finishes while the game is paused.
/// </summary>
public class Shaker : MonoBehaviour
{
    /// <summary>Matches the Pixel Perfect Camera / BattleSprites PPU.</summary>
    private const float PixelsPerUnit = 20f;

    private Vector3 basePosition;
    private Coroutine routine;

    /// <summary>Strength is in screen pixels; larger values shake harder.</summary>
    public void Shake(float strengthPx = 2f, float duration = 0.18f)
    {
        if (routine != null)
        {
            StopCoroutine(routine);
        }
        else
        {
            basePosition = transform.position;
        }
        routine = StartCoroutine(ShakeRoutine(strengthPx, duration));
    }

    private IEnumerator ShakeRoutine(float strengthPx, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float falloff = 1f - t / duration;
            float amp = Mathf.Max(0f, Mathf.Round(strengthPx * falloff));
            int sign = Mathf.FloorToInt(t * 30f) % 2 == 0 ? 1 : -1;
            float x = Mathf.Round(Random.Range(-amp, amp));
            float y = Mathf.Round(Random.Range(-amp, amp)) * sign;
            transform.position = basePosition + new Vector3(x / PixelsPerUnit, y / PixelsPerUnit, 0f);
            yield return null;
        }

        transform.position = basePosition;
        routine = null;
    }
}
