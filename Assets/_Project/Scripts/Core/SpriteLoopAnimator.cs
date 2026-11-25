using UnityEngine;

/// <summary>
/// Looping idle animation for NPCs and battle enemies: cycles <see cref="frames"/> on a
/// SpriteRenderer and can also bob it up and down. Plain sprite arrays instead of an Animator,
/// like <see cref="PlayerSpriteAnimator"/>.
///
/// The bob moves the renderer's own transform, snapped to whole screen pixels (PPU 20), so only use
/// it when the renderer sits on a child (battle "Body"). On overworld objects the renderer shares the
/// transform with the collider / trigger, so any movement there is drawn into the frames instead.
/// Uses scaled time: the animation stops while the game is paused.
/// </summary>
public class SpriteLoopAnimator : MonoBehaviour
{
    /// <summary>Matches the Pixel Perfect Camera / BattleSprites PPU.</summary>
    private const float PixelsPerUnit = 20f;

    [SerializeField] private SpriteRenderer target;
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 6f;
    [Tooltip("Bob height in screen pixels (0 = no bob). Moves the target's transform.")]
    [SerializeField] private float bobPx;
    [SerializeField] private float bobPeriod = 1.6f;
    [Tooltip("Start at a random point of the loop so two copies never move in lockstep.")]
    [SerializeField] private bool randomStart = true;

    private float time;
    private Vector3 restPosition;

    /// <summary>Sets everything up from code (battle enemies are built at runtime).</summary>
    public void Configure(SpriteRenderer renderer, Sprite[] frameSprites, float fps, float bob, float period = 1.6f)
    {
        bool wasEnabled = enabled;
        enabled = false; // restores the old rest position before the target changes
        target = renderer;
        frames = frameSprites;
        framesPerSecond = fps;
        bobPx = bob;
        bobPeriod = period;
        enabled = wasEnabled;
    }

    private void Awake()
    {
        if (target == null) target = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (target == null) return;
        restPosition = target.transform.localPosition;
        time = randomStart ? Random.Range(0f, 10f) : 0f;
        Apply();
    }

    private void OnDisable()
    {
        if (target == null) return;
        target.transform.localPosition = restPosition;
        if (frames != null && frames.Length > 0 && frames[0] != null) target.sprite = frames[0];
    }

    private void Update()
    {
        time += Time.deltaTime;
        Apply();
    }

    private void Apply()
    {
        if (target == null) return;
        if (frames != null && frames.Length > 0)
        {
            int index = (int)(time * framesPerSecond) % frames.Length;
            if (frames[index] != null) target.sprite = frames[index];
        }
        if (bobPx > 0f && bobPeriod > 0f)
        {
            float px = Mathf.Round(Mathf.Sin(time * Mathf.PI * 2f / bobPeriod) * bobPx);
            target.transform.localPosition = restPosition + new Vector3(0f, px / PixelsPerUnit, 0f);
        }
    }
}
