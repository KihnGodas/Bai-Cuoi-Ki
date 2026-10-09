using UnityEngine;

/// <summary>
/// Opens <see cref="nextSceneName"/> on start through <see cref="SceneLoader"/> (with fade).
/// </summary>
public class BootLoader : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Ruins_L01";

    private void Start()
    {
        SceneLoader.Instance.LoadScene(nextSceneName);
    }
}
