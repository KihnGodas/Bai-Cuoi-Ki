/// <summary>
/// Anything the player can press Z on: signs, NPCs, chests, switches...
/// The object needs a Collider2D (solid or trigger) so <see cref="PlayerInteractor"/> can find it.
/// </summary>
public interface IInteractable
{
    void Interact(PlayerController player);
}
