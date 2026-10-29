using UnityEngine;

/// <summary>One hole of a <see cref="RelicPedestal"/> (child of it). Z hands over to the pedestal.</summary>
public class RelicSlot : MonoBehaviour, IInteractable
{
    [Tooltip("Shows the piece placed here. Leave empty to use the SpriteRenderer on this object.")]
    [SerializeField] private SpriteRenderer pieceRenderer;

    public ItemData Piece { get; private set; }

    private void Awake()
    {
        if (pieceRenderer == null) pieceRenderer = GetComponent<SpriteRenderer>();
    }

    public void Interact(PlayerController player) => GetComponentInParent<RelicPedestal>().Use(this);

    public void Show(ItemData piece, Sprite sprite)
    {
        Piece = piece;
        if (pieceRenderer == null) return;
        pieceRenderer.enabled = piece != null && sprite != null;
        pieceRenderer.sprite = sprite;
    }
}
