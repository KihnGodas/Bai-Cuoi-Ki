using System;
using UnityEngine;

/// <summary>
/// Open / close animation for a UI element, pixel-RPG style: short, snappy, positions snapped to
/// whole reference pixels. <see cref="Show"/> activates the object and plays the entrance;
/// <see cref="Hide"/> plays the exit (a bit faster) and then deactivates it. Calling one during the
/// other reverses from the current frame, so menus can be opened / closed at any time.
/// Runs on unscaled time: it also animates while the game is paused.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class UIPanelAnim : MonoBehaviour
{
    public enum Style
    {
        /// <summary>Alpha only.</summary>
        Fade,
        /// <summary>Grows from 60 % with a small overshoot (dialog boxes).</summary>
        Pop,
        /// <summary>Opens vertically from its pivot (text boxes).</summary>
        GrowY,
        /// <summary>Comes in from the left / right / below / above.</summary>
        FromLeft,
        FromRight,
        FromBelow,
        /// <summary>Falls from above and settles with a small bounce.</summary>
        Drop,
    }

    private const float ExitSpeedUp = 1.4f;

    private RectTransform rt;
    private CanvasGroup group;
    private Style style;
    private float duration;
    private float distance;
    private Vector2 restPosition;
    private Vector3 restScale;

    private float t;        // 0 = hidden, 1 = shown
    private int direction;  // +1 showing, -1 hiding, 0 idle
    private float delay;
    private Action onHidden;

    public bool IsShowing => gameObject.activeSelf && direction >= 0;

    /// <summary>Adds the animation. The element's current position / scale is its resting state.</summary>
    public static UIPanelAnim Add(RectTransform target, Style style, float duration = 0.14f, float distance = 24f)
    {
        var anim = target.GetComponent<UIPanelAnim>();
        if (anim == null) anim = target.gameObject.AddComponent<UIPanelAnim>();
        anim.rt = target;
        anim.group = target.GetComponent<CanvasGroup>();
        anim.group.interactable = false;
        anim.group.blocksRaycasts = false;
        // Pop grows from the middle, whatever pivot the element was built with.
        if (style == Style.Pop) SetPivotKeepingPlace(target, new Vector2(0.5f, 0.5f));
        anim.style = style;
        anim.duration = Mathf.Max(0.01f, duration);
        anim.distance = distance;
        anim.restPosition = target.anchoredPosition;
        anim.restScale = target.localScale;
        return anim;
    }

    public void Show(float startDelay = 0f)
    {
        if (!gameObject.activeSelf)
        {
            t = 0f;
            gameObject.SetActive(true);
        }
        direction = 1;
        delay = startDelay;
        onHidden = null;
        Apply();
    }

    public void Hide(Action hidden = null)
    {
        if (!gameObject.activeSelf)
        {
            hidden?.Invoke();
            return;
        }
        direction = -1;
        delay = 0f;
        onHidden = hidden;
    }

    public void ShowInstant()
    {
        gameObject.SetActive(true);
        t = 1f;
        direction = 0;
        Apply();
    }

    public void HideInstant()
    {
        t = 0f;
        direction = 0;
        onHidden = null;
        Apply();
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (direction == 0) return;
        float dt = Time.unscaledDeltaTime;
        if (delay > 0f)
        {
            delay -= dt;
            return;
        }

        float speed = (direction > 0 ? 1f : ExitSpeedUp) / duration;
        t = Mathf.Clamp01(t + direction * speed * dt);
        Apply();

        if (direction > 0 && t >= 1f)
        {
            direction = 0;
        }
        else if (direction < 0 && t <= 0f)
        {
            direction = 0;
            gameObject.SetActive(false);
            var callback = onHidden;
            onHidden = null;
            callback?.Invoke();
        }
    }

    private void Apply()
    {
        float smooth = EaseOutCubic(t);
        float back = EaseOutBack(t);

        group.alpha = style == Style.Fade ? t : Mathf.Clamp01(t * 2f);

        var offset = Vector2.zero;
        var scale = restScale;
        switch (style)
        {
            case Style.Pop:
                scale = restScale * Mathf.LerpUnclamped(0.6f, 1f, back);
                break;
            case Style.GrowY:
                scale = new Vector3(restScale.x, restScale.y * smooth, restScale.z);
                break;
            case Style.FromLeft:
                offset = new Vector2(-distance * (1f - smooth), 0f);
                break;
            case Style.FromRight:
                offset = new Vector2(distance * (1f - smooth), 0f);
                break;
            case Style.FromBelow:
                offset = new Vector2(0f, -distance * (1f - smooth));
                break;
            case Style.Drop:
                offset = new Vector2(0f, distance * (1f - back));
                break;
        }

        rt.localScale = scale;
        if (style != Style.Fade && style != Style.Pop && style != Style.GrowY)
        {
            // Whole reference pixels: no half-pixel shimmer on the pixel font while it slides.
            rt.anchoredPosition = restPosition + new Vector2(Mathf.Round(offset.x), Mathf.Round(offset.y));
        }
    }

    private static void SetPivotKeepingPlace(RectTransform rt, Vector2 pivot)
    {
        var shift = Vector2.Scale(pivot - rt.pivot, rt.rect.size);
        rt.pivot = pivot;
        rt.anchoredPosition += shift;
    }

    private static float EaseOutCubic(float x) => 1f - Mathf.Pow(1f - x, 3f);

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }
}
