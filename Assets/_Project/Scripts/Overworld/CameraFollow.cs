using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Follows the player, clamped to the <see cref="RoomBounds"/> the player is currently in.
/// If a room is smaller than the view on an axis, the camera centers on the room on that axis.
/// Moving between rooms glides to the new clamp; entering a scene / teleporting snaps.
/// Works with the URP Pixel Perfect Camera (which handles pixel snapping).
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Main { get; private set; }

    [SerializeField] private Transform target;
    [Tooltip("Visual center of the player relative to its pivot (feet).")]
    [SerializeField] private Vector2 targetOffset = new Vector2(0f, 0.75f);
    [SerializeField] private float roomChangeSmoothTime = 0.15f;

    private readonly List<RoomBounds> rooms = new List<RoomBounds>();
    private Camera cam;
    private Vector3 velocity;
    private bool gliding;

    private RoomBounds CurrentRoom => rooms.Count > 0 ? rooms[rooms.Count - 1] : null;

    private void Awake()
    {
        Main = this;
        cam = GetComponent<Camera>();
    }

    private void OnDestroy()
    {
        if (Main == this) Main = null;
    }

    private void Start()
    {
        if (target == null)
        {
            var player = FindFirstObjectByType<PlayerController>();
            if (player != null) target = player.transform;
        }
        SnapToTarget();
    }

    public void EnterRoom(RoomBounds room)
    {
        rooms.Remove(room);
        rooms.Add(room);
        gliding = true;
    }

    public void ExitRoom(RoomBounds room)
    {
        if (rooms.Remove(room)) gliding = true;
    }

    /// <summary>Jumps straight to the target, re-detecting the room it stands in.</summary>
    public void SnapToTarget()
    {
        if (target == null) return;

        rooms.Clear();
        foreach (var r in FindObjectsByType<RoomBounds>(FindObjectsSortMode.None))
        {
            if (r.Contains(target.position)) rooms.Add(r);
        }

        transform.position = DesiredPosition();
        velocity = Vector3.zero;
        gliding = false;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        var desired = DesiredPosition();
        if (gliding)
        {
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, roomChangeSmoothTime);
            if ((transform.position - desired).sqrMagnitude < 0.0001f) gliding = false;
        }
        else
        {
            transform.position = desired;
        }
    }

    private Vector3 DesiredPosition()
    {
        Vector2 p = (Vector2)target.position + targetOffset;
        var room = CurrentRoom;
        if (room != null)
        {
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            var b = room.Bounds;
            p.x = ClampAxis(p.x, b.min.x, b.max.x, halfW);
            p.y = ClampAxis(p.y, b.min.y, b.max.y, halfH);
        }
        return new Vector3(p.x, p.y, transform.position.z);
    }

    private static float ClampAxis(float value, float min, float max, float halfView)
    {
        if (max - min <= halfView * 2f) return (min + max) * 0.5f;
        return Mathf.Clamp(value, min + halfView, max - halfView);
    }
}
