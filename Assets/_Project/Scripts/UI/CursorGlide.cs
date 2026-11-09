using UnityEngine;

/// <summary>
/// Makes the heart cursor glide to its new option in a few frames instead of jumping, snapped to
/// whole reference pixels. Unscaled time, so it works in the pause menu.
/// </summary>
public class CursorGlide : MonoBehaviour
{
    private const float Sharpness = 30f; // higher = faster; ≈ 0.1 s to arrive

    private RectTransform rt;
    private Vector2 target;
    private Vector2 position;

    /// <summary>Moves toward <paramref name="anchored"/>; <paramref name="snap"/> jumps there at once.</summary>
    public void MoveTo(Vector2 anchored, bool snap)
    {
        if (rt == null) rt = (RectTransform)transform;
        target = anchored;
        if (snap) position = target;
        Apply();
    }

    private void Update()
    {
        if (position == target) return;
        position = Vector2.Lerp(position, target, 1f - Mathf.Exp(-Sharpness * Time.unscaledDeltaTime));
        if ((position - target).sqrMagnitude < 0.25f) position = target;
        Apply();
    }

    private void Apply() => rt.anchoredPosition = new Vector2(Mathf.Round(position.x), Mathf.Round(position.y));
}
