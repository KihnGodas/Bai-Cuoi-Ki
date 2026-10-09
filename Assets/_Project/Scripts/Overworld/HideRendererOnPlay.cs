using UnityEngine;

/// <summary>
/// Hides a debug-only renderer (e.g. the collision Tilemap) when the game runs,
/// while keeping it visible in the Scene view for editing.
/// </summary>
public class HideRendererOnPlay : MonoBehaviour
{
    private void Awake()
    {
        if (TryGetComponent(out Renderer r))
        {
            r.enabled = false;
        }
    }
}
