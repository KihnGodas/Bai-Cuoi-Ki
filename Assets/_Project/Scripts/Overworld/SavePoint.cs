using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Campfire: pressing Z restores all HP, then opens the <see cref="SaveMenu"/>. Saving stores
/// this scene + <see cref="spawnId"/> (a SpawnPoint next to the fire) as the place to continue from.
/// </summary>
public class SavePoint : MonoBehaviour, IInteractable
{
    /// <summary>Raised every time the player rests here (Phase 4: relight the torch).</summary>
    public static event Action<SavePoint> Rested;

    [SerializeField] private string locationName = "Tàn tích";
    [Tooltip("SpawnPoint used when continuing from this save.")]
    [SerializeField] private string spawnId = "campfire";
    [TextArea(2, 4)]
    [SerializeField] private List<string> lines = new List<string>
    {
        "* (Ánh lửa trại bập bùng sưởi ấm bạn.)\n* (Bạn tràn đầy quyết tâm.)",
    };

    private void Awake()
    {
        if (GetComponentInChildren<FireParticles>(true) == null)
            FireParticles.Create(transform, new Vector2(0f, 0.35f), 1f, 14f);
    }

    public void Interact(PlayerController player)
    {
        GameState.Player.HealFull();
        AudioManager.Play(Sfx.Heal);
        Rested?.Invoke(this);

        var pages = new List<string>(lines) { "* HP đã hồi đầy." };
        string scene = gameObject.scene.name;
        DialogueRunner.Instance.Play(pages, () => SaveMenu.Instance.Open(locationName, scene, spawnId));
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Rested = null;
}
