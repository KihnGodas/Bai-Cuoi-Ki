using UnityEngine;

/// <summary>
/// An enemy in the overworld. Talking to it (Z) — or touching it when <see cref="startOnTouch"/> —
/// plays an optional dialogue, then starts the battle. Once the encounter is resolved
/// (killed or spared) the object hides itself.
/// </summary>
public class EncounterTrigger : MonoBehaviour, IInteractable
{
    [SerializeField] private Encounter encounter = new Encounter();
    [Tooltip("Optional lines before the battle starts.")]
    [SerializeField] private DialogueData preBattleDialogue;
    [Tooltip("Start the battle by walking into this trigger instead of pressing Z.")]
    [SerializeField] private bool startOnTouch;
    [SerializeField] private bool hideWhenResolved = true;

    public Encounter Encounter => encounter;

    private void Start()
    {
        if (hideWhenResolved && GameState.IsResolved(encounter.id))
        {
            gameObject.SetActive(false);
        }
    }

    public void Interact(PlayerController player) => Begin(player);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!startOnTouch || GameInput.IsLocked) return;
        if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent(out PlayerController player))
        {
            Begin(player);
        }
    }

    private void Begin(PlayerController player)
    {
        if (!encounter.enemies.Exists(e => e != null))
        {
            Debug.LogWarning($"[EncounterTrigger] '{name}' chưa có kẻ địch (hoặc tham chiếu bị mất).", this);
            return;
        }
        if (preBattleDialogue != null)
        {
            DialogueRunner.Instance.Play(preBattleDialogue, () => SceneLoader.Instance.StartBattle(encounter, player));
        }
        else
        {
            SceneLoader.Instance.StartBattle(encounter, player);
        }
    }
}
