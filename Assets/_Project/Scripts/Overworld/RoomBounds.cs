using UnityEngine;

/// <summary>
/// Trigger area describing one room (or corridor). While the player is inside, the camera is
/// clamped to this box. Draw the box over everything the camera may show, walls included.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class RoomBounds : MonoBehaviour
{
    private BoxCollider2D box;

    public Bounds Bounds => box.bounds;

    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
        box.isTrigger = true;
    }

    public bool Contains(Vector2 point) => box.OverlapPoint(point);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsPlayer(other)) CameraFollow.Main?.EnterRoom(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (IsPlayer(other)) CameraFollow.Main?.ExitRoom(this);
    }

    private static bool IsPlayer(Collider2D other) =>
        other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<PlayerController>(out _);

    private void OnDrawGizmos()
    {
        var b = GetComponent<BoxCollider2D>();
        if (b == null) return;
        Gizmos.color = new Color(1f, 0.8f, 0f, 0.8f);
        Gizmos.DrawWireCube(b.bounds.center, b.bounds.size);
    }
}
