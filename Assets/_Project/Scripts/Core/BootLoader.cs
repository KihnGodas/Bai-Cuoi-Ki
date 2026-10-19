using UnityEngine;

/// <summary>
/// Game entry point. Continues from the save file (the campfire it was made at) if there is one,
/// otherwise starts a new game in <see cref="nextSceneName"/>.
/// Phase 6 replaces this with the Main Menu (New Game / Continue / Quit).
/// </summary>
public class BootLoader : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Ruins_L01";
    [Tooltip("Editor testing: always start a new game, ignoring the save file.")]
    [SerializeField] private bool ignoreSave;

    private void Start()
    {
        if (!ignoreSave && SaveSystem.TryLoad(out var save))
        {
            SceneLoader.Instance.LoadScene(save.scene, save.spawnId);
            return;
        }

        GameState.NewGame();
        SceneLoader.Instance.LoadScene(nextSceneName);
    }
}
