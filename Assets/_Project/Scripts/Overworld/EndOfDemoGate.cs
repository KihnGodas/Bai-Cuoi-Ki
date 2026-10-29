using UnityEngine;

/// <summary>
/// The gate out of the Ruins (L10, GDD): walking through it switches <see cref="ActionMemory"/> on
/// for good, saves (continuing puts the player back in front of the gate) and shows the
/// end-of-demo screen.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class EndOfDemoGate : MonoBehaviour
{
    [SerializeField] private string endScene = "Demo_End";
    [Tooltip("SpawnPoint in front of the gate, used when continuing the save.")]
    [SerializeField] private string spawnId = "gate";
    [SerializeField] private string locationName = "Tàn tích - Cổng ra Snow";

    private bool used;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used || GameInput.IsLocked) return;
        if (other.attachedRigidbody == null || !other.attachedRigidbody.TryGetComponent<PlayerController>(out _)) return;

        used = true;
        ActionMemory.Activate();
        SaveSystem.Save(gameObject.scene.name, spawnId, locationName);
        SceneLoader.Instance.LoadScene(endScene);
    }
}
