using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// On Z, looks for an <see cref="IInteractable"/> in a small box just in front of the player's
/// feet (in the facing direction) and calls it.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerInteractor : MonoBehaviour
{
    [Tooltip("Probe center offset from the pivot (feet) before applying the facing direction.")]
    [SerializeField] private Vector2 feetOffset = new Vector2(0f, 0.2f);
    [SerializeField] private float reach = 0.5f;
    [SerializeField] private Vector2 probeSize = new Vector2(0.5f, 0.5f);

    private readonly List<Collider2D> hits = new List<Collider2D>();
    private PlayerController player;
    private ContactFilter2D filter;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        filter = ContactFilter2D.noFilter;
        filter.useTriggers = true;
    }

    private void Update()
    {
        if (GameInput.IsBlocked || !GameInput.InteractPressed) return;

        int count = Physics2D.OverlapBox(ProbeCenter(), probeSize, 0f, filter, hits);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].attachedRigidbody != null && hits[i].attachedRigidbody.gameObject == gameObject) continue;
            var target = hits[i].GetComponentInParent<IInteractable>();
            if (target != null)
            {
                target.Interact(player);
                return;
            }
        }
    }

    private Vector2 ProbeCenter()
    {
        var facing = player != null ? player.Facing : Vector2Int.down;
        return (Vector2)transform.position + feetOffset + (Vector2)facing * reach;
    }

    private void OnDrawGizmosSelected()
    {
        if (player == null) player = GetComponent<PlayerController>();
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(ProbeCenter(), probeSize);
    }
}
