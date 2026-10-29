using System.Collections;
using UnityEngine;

/// <summary>
/// Narration played once when the player first enters a scene (L1: falling down the old well).
/// Waits for the scene fade-in to finish. With <see cref="flagId"/> it never plays again
/// (also after saving); without one it plays every time the scene loads.
/// </summary>
public class SceneIntroDialogue : MonoBehaviour
{
    [Tooltip("Unique id (e.g. 'L01_Intro') so the narration only plays once.")]
    [SerializeField] private string flagId;
    [SerializeField] private DialogueData dialogue;

    private IEnumerator Start()
    {
        if (dialogue == null || GameState.HasFlag(flagId)) yield break;
        while (SceneLoader.Instance != null && SceneLoader.Instance.IsBusy) yield return null;
        GameState.SetFlag(flagId);
        DialogueRunner.Instance.Play(dialogue);
    }
}
