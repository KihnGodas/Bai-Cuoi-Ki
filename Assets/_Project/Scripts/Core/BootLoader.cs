using UnityEngine;

/// <summary>
/// Game entry point: [Systems] is already up (see <see cref="Systems"/>), so it only opens the
/// main menu, which handles New Game / Continue.
/// </summary>
public class BootLoader : MonoBehaviour
{
    [SerializeField] private string menuScene = MainMenuScreen.SceneName;

    private void Start() => SceneLoader.Instance.LoadScene(menuScene);
}
