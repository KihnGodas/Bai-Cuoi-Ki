using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Thin wrapper over the project-wide "Overworld" action map (InputSystem_Actions).
/// Systems that take control away from the player (dialogue, scene fades, cutscenes) call
/// <see cref="Lock"/> / <see cref="Unlock"/> with themselves as owner, so they never unlock each other.
/// Raw button reads still work while locked — the lock only tells gameplay (player movement,
/// interaction) to stand still.
/// </summary>
public static class GameInput
{
    private static InputAction move;
    private static InputAction interact;
    private static InputAction cancel;
    private static InputAction menu;

    private static readonly HashSet<object> locks = new HashSet<object>();
    private static int lastUnlockFrame = -1;

    public static bool IsLocked => locks.Count > 0;

    /// <summary>
    /// True while locked and on the frame the last lock was released, so the key press that
    /// closed a dialogue does not immediately trigger a new interaction.
    /// </summary>
    public static bool IsBlocked => IsLocked || lastUnlockFrame == Time.frameCount;

    public static Vector2 Move => Ensure() ? move.ReadValue<Vector2>() : Vector2.zero;
    public static bool InteractPressed => Ensure() && interact.WasPressedThisFrame();
    public static bool CancelPressed => Ensure() && cancel.WasPressedThisFrame();
    public static bool MenuPressed => Ensure() && menu.WasPressedThisFrame();

    public static void Lock(object owner) => locks.Add(owner);

    public static void Unlock(object owner)
    {
        if (locks.Remove(owner) && locks.Count == 0)
        {
            lastUnlockFrame = Time.frameCount;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        // Needed when "Enter Play Mode Options" skips the domain reload.
        move = interact = cancel = menu = null;
        locks.Clear();
        lastUnlockFrame = -1;
    }

    private static bool Ensure()
    {
        if (move != null) return true;

        var map = InputSystem.actions?.FindActionMap("Overworld");
        if (map == null)
        {
            Debug.LogError("[GameInput] Không tìm thấy action map 'Overworld' trong project-wide actions.");
            return false;
        }

        move = map.FindAction("Move", true);
        interact = map.FindAction("Interact", true);
        cancel = map.FindAction("Cancel", true);
        menu = map.FindAction("Menu", true);
        map.Enable();
        return true;
    }
}
