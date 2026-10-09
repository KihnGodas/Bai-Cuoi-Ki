using UnityEngine;

/// <summary>
/// Where the player appears when entering a scene (or teleporting inside it).
/// <see cref="RoomTransition"/> targets a spawn by <see cref="Id"/>; "start" is the default.
/// </summary>
public class SpawnPoint : MonoBehaviour
{
    public const string DefaultId = "start";

    [SerializeField] private string id = DefaultId;
    [SerializeField] private Vector2Int facing = Vector2Int.down;

    public string Id => id;
    public Vector2Int Facing => facing;

    public static SpawnPoint Find(string spawnId)
    {
        foreach (var s in FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None))
        {
            if (s.id == spawnId) return s;
        }
        return null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)(Vector2)facing * 0.6f);
    }
}
