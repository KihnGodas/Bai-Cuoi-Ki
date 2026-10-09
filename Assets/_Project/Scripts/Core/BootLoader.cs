using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Phase 0: minimal boot loader. Opens <see cref="nextSceneName"/> on start.
/// Phase 1 will replace this with a proper SceneLoader (fade, additive Battle, ...).
/// </summary>
public class BootLoader : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Ruins_L01";

    private void Start()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
