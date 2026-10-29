using UnityEngine;

/// <summary>
/// Trigger area of a dark room: while the player is inside, the scene light dims and only the
/// <see cref="PlayerTorch"/> (and lit <see cref="LampPillar"/>s) light the way. Usually drawn
/// over the same area as the room's <see cref="RoomBounds"/>.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class DarkZone : MonoBehaviour
{
    private bool playerInside;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (playerInside || !TryGetPlayer(other, out var player)) return;
        playerInside = true;
        PlayerTorch.For(player);
        PlayerTorch.EnterDarkness();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!playerInside || !TryGetPlayer(other, out _)) return;
        playerInside = false;
        PlayerTorch.ExitDarkness();
    }

    private void OnDisable()
    {
        if (!playerInside) return;
        playerInside = false;
        PlayerTorch.ExitDarkness();
    }

    private static bool TryGetPlayer(Collider2D other, out PlayerController player)
    {
        player = null;
        return other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent(out player);
    }

    private void OnDrawGizmos()
    {
        var b = GetComponent<BoxCollider2D>();
        if (b == null) return;
        Gizmos.color = new Color(0.4f, 0.2f, 0.8f, 0.8f);
        Gizmos.DrawWireCube(b.bounds.center, b.bounds.size);
    }
}
