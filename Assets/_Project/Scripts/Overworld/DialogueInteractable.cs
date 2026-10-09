using UnityEngine;

/// <summary>Signs / simple NPCs: pressing Z plays a <see cref="DialogueData"/>.</summary>
public class DialogueInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueData dialogue;

    public void Interact(PlayerController player)
    {
        if (dialogue == null)
        {
            Debug.LogWarning($"[DialogueInteractable] '{name}' chưa gán DialogueData.", this);
            return;
        }
        DialogueRunner.Instance.Play(dialogue);
    }
}
