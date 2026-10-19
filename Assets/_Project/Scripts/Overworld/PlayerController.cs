using UnityEngine;

/// <summary>
/// 4-direction overworld movement. When two directions are held, the most recently pressed
/// axis wins (classic RPG feel, no diagonal movement). Stands still while <see cref="GameInput"/>
/// is locked. On scene load the player places itself at the spawn chosen by <see cref="SceneLoader"/>.
///
/// Expected setup: pivot at the feet, Rigidbody2D (Dynamic, gravity 0, freeze rotation) and a
/// small BoxCollider2D around the feet so the player can walk "behind" tall props.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;

    private Rigidbody2D rb;
    private Vector2 moveDir;
    private bool horizontalPriority;
    private bool prevHorizontal;
    private bool prevVertical;

    public Vector2Int Facing { get; private set; } = Vector2Int.down;
    public bool IsMoving => moveDir != Vector2.zero;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (SceneLoader.TryTakePendingPosition(out var position, out var facing))
        {
            PlaceAt(position, facing);
            return;
        }
        var spawn = SpawnPoint.Find(SceneLoader.PendingSpawnId) ?? SpawnPoint.Find(SpawnPoint.DefaultId);
        if (spawn != null) PlaceAt(spawn);
    }

    private void Update()
    {
        moveDir = GameInput.IsLocked ? Vector2.zero : ToFourWay(GameInput.Move);
        if (moveDir != Vector2.zero)
        {
            Facing = Vector2Int.RoundToInt(moveDir);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveDir * moveSpeed;
    }

    public void PlaceAt(SpawnPoint spawn) => PlaceAt(spawn.transform.position, spawn.Facing);

    public void PlaceAt(Vector2 position, Vector2Int facing)
    {
        transform.position = position;
        rb.position = position;
        rb.linearVelocity = Vector2.zero;
        Facing = facing;
        moveDir = Vector2.zero;
    }

    private Vector2 ToFourWay(Vector2 raw)
    {
        const float deadZone = 0.3f;
        bool h = Mathf.Abs(raw.x) > deadZone;
        bool v = Mathf.Abs(raw.y) > deadZone;

        if (h && !prevHorizontal) horizontalPriority = true;
        if (v && !prevVertical) horizontalPriority = false;
        prevHorizontal = h;
        prevVertical = v;

        if (h && (!v || horizontalPriority)) return new Vector2(Mathf.Sign(raw.x), 0f);
        if (v) return new Vector2(0f, Mathf.Sign(raw.y));
        return Vector2.zero;
    }
}
