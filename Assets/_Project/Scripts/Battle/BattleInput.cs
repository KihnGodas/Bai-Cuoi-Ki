using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Thin wrapper over the project-wide "Battle" action map (Move, Confirm, Cancel).</summary>
public static class BattleInput
{
    private static InputAction move;
    private static InputAction confirm;
    private static InputAction cancel;

    public static Vector2 Move => Ensure() ? move.ReadValue<Vector2>() : Vector2.zero;
    public static bool ConfirmPressed => Ensure() && confirm.WasPressedThisFrame();
    public static bool CancelPressed => Ensure() && cancel.WasPressedThisFrame();
    public static bool CancelHeld => Ensure() && cancel.IsPressed();

    /// <summary>Menu navigation: one step per key press (-1, 0, +1 on each axis).</summary>
    public static Vector2Int NavigatePressed
    {
        get
        {
            if (!Ensure() || !move.WasPressedThisFrame()) return Vector2Int.zero;
            var v = move.ReadValue<Vector2>();
            if (Mathf.Abs(v.x) >= Mathf.Abs(v.y)) return new Vector2Int(v.x > 0.3f ? 1 : v.x < -0.3f ? -1 : 0, 0);
            return new Vector2Int(0, v.y > 0.3f ? 1 : v.y < -0.3f ? -1 : 0);
        }
    }

    /// <summary>Paused: the battle map is disabled so menus / the soul ignore every key.</summary>
    public static void SetPaused(bool paused)
    {
        if (!Ensure()) return;
        if (paused) move.actionMap.Disable();
        else move.actionMap.Enable();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => move = confirm = cancel = null;

    private static bool Ensure()
    {
        if (move != null) return true;

        var map = InputSystem.actions?.FindActionMap("Battle");
        if (map == null)
        {
            Debug.LogError("[BattleInput] Không tìm thấy action map 'Battle' trong project-wide actions.");
            return false;
        }

        move = map.FindAction("Move", true);
        confirm = map.FindAction("Confirm", true);
        cancel = map.FindAction("Cancel", true);
        map.Enable();
        return true;
    }
}
