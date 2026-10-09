using UnityEngine;

/// <summary>
/// Doorway / exit trigger. Walking into it fades out and moves the player to
/// <see cref="targetSpawnId"/> — in <see cref="targetScene"/> if set, otherwise in the current scene.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class RoomTransition : MonoBehaviour
{
    [Tooltip("Scene to load. Leave empty to teleport inside the current scene.")]
    [SerializeField] private string targetScene;
    [SerializeField] private string targetSpawnId = SpawnPoint.DefaultId;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameInput.IsLocked) return;
        if (other.attachedRigidbody == null || !other.attachedRigidbody.TryGetComponent(out PlayerController player)) return;

        if (string.IsNullOrEmpty(targetScene))
        {
            SceneLoader.Instance.Teleport(player, targetSpawnId);
        }
        else
        {
            SceneLoader.Instance.LoadScene(targetScene, targetSpawnId);
        }
    }

    private void OnDrawGizmos()
    {
        var b = GetComponent<BoxCollider2D>();
        if (b == null) return;
        Gizmos.color = new Color(0.3f, 0.6f, 1f, 0.8f);
        Gizmos.DrawWireCube(b.bounds.center, b.bounds.size);
    }
}
