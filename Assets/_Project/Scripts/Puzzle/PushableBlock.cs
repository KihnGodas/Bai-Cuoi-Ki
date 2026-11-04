using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stone block the player pushes one tile at a time by walking into it for
/// <see cref="pushDelay"/> seconds. Snaps to the tile grid (pivot = bottom-center of a cell).
/// It does not move into anything solid (walls, other blocks, closed doors) and can press
/// <see cref="FloorSwitch"/>es. Pushed into a <see cref="Pit"/> it drops in and fills it.
/// <see cref="ResetButton"/> sends blocks back to where they started.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PushableBlock : MonoBehaviour
{
    public static readonly List<PushableBlock> All = new List<PushableBlock>();

    [Tooltip("Unique id (e.g. 'L07_Block1'). Needed when the block can fill a saved Pit, so it stays gone.")]
    [SerializeField] private string flagId;
    [SerializeField] private float pushDelay = 0.2f;
    [SerializeField] private float moveTime = 0.25f;

    private readonly Collider2D[] overlaps = new Collider2D[8];
    private Rigidbody2D rb;
    private BoxCollider2D box;
    private ContactFilter2D solidFilter;
    private Vector2 startPosition;
    private PlayerController pusher;
    private float lastContactTime = -1f;
    private float pushTimer;
    private Coroutine moving;

    public bool IsMoving => moving != null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.useFullKinematicContacts = true; // so static triggers (floor switches) see the block
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        box = GetComponent<BoxCollider2D>();

        solidFilter = ContactFilter2D.noFilter;
        solidFilter.useTriggers = false;

        transform.position = Snap(transform.position);
        startPosition = transform.position;
    }

    private void Start()
    {
        if (GameState.HasFlag(flagId)) gameObject.SetActive(false);
    }

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.rigidbody != null && collision.rigidbody.TryGetComponent(out PlayerController player))
        {
            pusher = player;
            lastContactTime = Time.time;
        }
    }

    private void Update()
    {
        if (IsMoving || pusher == null || Time.time - lastContactTime > 0.1f || !IsPushedBy(pusher))
        {
            pushTimer = 0f;
            return;
        }
        pushTimer += Time.deltaTime;
        if (pushTimer < pushDelay) return;
        pushTimer = 0f;
        TryMove(pusher.Facing);
    }

    /// <summary>Back to the start tile (Reset button).</summary>
    public void ResetToStart()
    {
        if (moving != null) StopCoroutine(moving);
        moving = null;
        rb.position = startPosition;
        transform.position = startPosition;
        pushTimer = 0f;
    }

    public bool TryMove(Vector2Int dir)
    {
        if (IsMoving || dir == Vector2Int.zero) return false;
        var target = (Vector2)transform.position + dir;
        if (IsBlocked(target)) return false;
        moving = StartCoroutine(MoveRoutine(target));
        AudioManager.Play(Sfx.Push);
        return true;
    }

    private bool IsPushedBy(PlayerController player)
    {
        if (GameInput.IsLocked || !player.IsMoving) return false;
        var delta = (Vector2)box.bounds.center - player.GetComponent<Rigidbody2D>().position;
        var f = player.Facing;
        // The player must face the block and be roughly lined up with it.
        if (f.x != 0) return Mathf.Sign(delta.x) == f.x && Mathf.Abs(delta.y) < 0.75f;
        return Mathf.Sign(delta.y) == f.y && Mathf.Abs(delta.x) < 0.5f;
    }

    private bool IsBlocked(Vector2 targetPivot)
    {
        var center = targetPivot + box.offset;
        int count = Physics2D.OverlapBox(center, box.size * 0.8f, 0f, solidFilter, overlaps);
        for (int i = 0; i < count; i++)
        {
            if (overlaps[i] == box) continue;
            if (overlaps[i].TryGetComponent(out Pit pit) && !pit.IsFilled) continue; // falls in
            return true;
        }
        return false;
    }

    private IEnumerator MoveRoutine(Vector2 target)
    {
        Vector2 from = rb.position;
        for (float t = 0f; t < moveTime; t += Time.fixedDeltaTime)
        {
            rb.MovePosition(Vector2.Lerp(from, target, t / moveTime));
            yield return new WaitForFixedUpdate();
        }
        rb.MovePosition(target);
        yield return new WaitForFixedUpdate();
        moving = null;

        var pit = Pit.At(target + box.offset);
        if (pit != null)
        {
            // The block becomes part of the bridge.
            AudioManager.Play(Sfx.Thud);
            pit.Fill();
            GameState.SetFlag(flagId);
            gameObject.SetActive(false);
        }
    }

    /// <summary>Pivot at the bottom-center of the nearest cell.</summary>
    private static Vector2 Snap(Vector2 p) => new Vector2(Mathf.Floor(p.x) + 0.5f, Mathf.Round(p.y));
}
