using System.Collections;
using UnityEngine;

/// <summary>
/// One weak floor tile: the 1st step cracks it, the 2nd collapses it and the player falls to
/// the floor below (<see cref="fallSpawnId"/>, in <see cref="fallScene"/> if set) — no HP lost.
/// A collapsed tile stays a hole until the scene reloads; walking into it drops the player again.
/// A "step" counts when the player's feet enter the tile, not when the collider grazes it.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class CrackedFloor : MonoBehaviour
{
    private enum State
    {
        Intact,
        Cracked,
        Collapsed,
    }

    [Tooltip("Scene of the floor below. Leave empty when it is in this scene.")]
    [SerializeField] private string fallScene;
    [SerializeField] private string fallSpawnId = "below";
    [Tooltip("Leave empty to look like normal floor until it cracks.")]
    [SerializeField] private Sprite intactSprite;
    [SerializeField] private Sprite crackedSprite;
    [SerializeField] private Sprite holeSprite;
    [Tooltip("Child renderer; it is moved so each sprite is centered on the tile whatever its pivot.")]
    [SerializeField] private SpriteRenderer visual;

    private BoxCollider2D box;
    private Rigidbody2D player;
    private bool feetInside;
    private State state;

    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
        box.isTrigger = true;
        if (visual == null) visual = GetComponentInChildren<SpriteRenderer>();
        Show();
        // FixedUpdate only runs while the player is on the tile (levels have ~80 of them).
        // Trigger messages still reach a disabled script.
        enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<PlayerController>(out _))
        {
            player = other.attachedRigidbody;
            enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.attachedRigidbody != null && other.attachedRigidbody == player)
        {
            player = null;
            feetInside = false;
            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (player == null) return;
        bool inside = box.OverlapPoint(player.position);
        if (inside && !feetInside) Step();
        feetInside = inside;
    }

    private void Step()
    {
        if (GameInput.IsLocked) return;
        switch (state)
        {
            case State.Intact:
                state = State.Cracked;
                AudioManager.Play(Sfx.Crack);
                Show();
                break;
            default:
                state = State.Collapsed;
                Show();
                StartCoroutine(FallRoutine(player.GetComponent<PlayerController>()));
                break;
        }
    }

    private IEnumerator FallRoutine(PlayerController who)
    {
        // Freeze for a beat over the hole, then drop.
        AudioManager.Play(Sfx.Collapse);
        GameInput.Lock(this);
        who.PlaceAt((Vector2)box.bounds.center - new Vector2(0f, 0.2f), who.Facing);
        yield return new WaitForSeconds(0.3f);
        GameInput.Unlock(this);

        if (string.IsNullOrEmpty(fallScene)) SceneLoader.Instance.Teleport(who, fallSpawnId);
        else SceneLoader.Instance.LoadScene(fallScene, fallSpawnId);
    }

    private void Show()
    {
        if (visual == null) return;
        var sprite = state == State.Intact ? intactSprite : state == State.Cracked ? crackedSprite : holeSprite;
        visual.enabled = sprite != null;
        if (sprite == null) return;
        visual.sprite = sprite;
        if (visual.transform != transform) visual.transform.localPosition = box.offset - (Vector2)sprite.bounds.center;
    }
}
