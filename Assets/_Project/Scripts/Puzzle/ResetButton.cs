using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Floor button at the entrance of a block room (GDD L3): stepping on it fades the screen and
/// puts the blocks back where they started, so a block pushed into a corner never soft-locks
/// the puzzle. Leave <see cref="blocks"/> empty to reset every block in the scene. The player has
/// to step off before it can be used again.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class ResetButton : MonoBehaviour
{
    [SerializeField] private List<PushableBlock> blocks = new List<PushableBlock>();
    [Tooltip("Shown while pressed. Leave empty to darken the idle sprite instead.")]
    [SerializeField] private Sprite pressedSprite;
    [TextArea(1, 3)]
    [SerializeField] private string text = "* (Cạch!)\n* (Các khối đá trở về chỗ cũ.)";

    private SpriteRenderer sr;
    private Sprite idleSprite;
    private bool pressed;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) idleSprite = sr.sprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (pressed || !IsPlayer(other) || GameInput.IsLocked) return;
        pressed = true;
        AudioManager.Play(Sfx.Click);
        ShowPressed(true);
        StartCoroutine(ResetRoutine());
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsPlayer(other)) return;
        pressed = false;
        ShowPressed(false);
    }

    private IEnumerator ResetRoutine()
    {
        GameInput.Lock(this);
        yield return ScreenFader.Instance.FadeOut();
        foreach (var b in blocks.Count > 0 ? blocks : new List<PushableBlock>(PushableBlock.All))
        {
            if (b != null && b.isActiveAndEnabled) b.ResetToStart();
        }
        yield return new WaitForFixedUpdate();
        yield return ScreenFader.Instance.FadeIn();
        GameInput.Unlock(this);
        if (!string.IsNullOrEmpty(text)) DialogueRunner.Instance.Play(new[] { text });
    }

    private void ShowPressed(bool on)
    {
        if (sr == null) return;
        if (pressedSprite != null) sr.sprite = on ? pressedSprite : idleSprite;
        else sr.color = on ? new Color(0.6f, 0.6f, 0.6f) : Color.white;
    }

    private static bool IsPlayer(Collider2D other) =>
        other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<PlayerController>(out _);
}
