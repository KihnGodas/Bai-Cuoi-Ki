using UnityEngine;

/// <summary>Adds real time to <see cref="GameState.PlayTime"/> (shown in the save menu).</summary>
public class PlayTimeCounter : MonoBehaviour
{
    private void Update() => GameState.PlayTime += Time.unscaledDeltaTime;
}
