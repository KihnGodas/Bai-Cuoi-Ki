using UnityEngine;

/// <summary>
/// Creates the persistent "[Systems]" object (fader, scene loader, dialogue, C menu, save menu,
/// play time) before the first
/// scene loads — whether the game starts from Boot or from any level opened in the Editor.
/// </summary>
public static class Systems
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        var go = new GameObject("[Systems]");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<ScreenFader>();
        go.AddComponent<SceneLoader>();
        go.AddComponent<DialogueRunner>();
        go.AddComponent<OverworldMenu>();
        go.AddComponent<SaveMenu>();
        go.AddComponent<PlayTimeCounter>();
    }
}
