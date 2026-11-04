using UnityEngine;

/// <summary>
/// Creates the persistent "[Systems]" object (audio, fader, scene loader, dialogue, C menu, save menu,
/// pause + settings menus, play time) before the first
/// scene loads — whether the game starts from Boot or from any level opened in the Editor.
/// </summary>
public static class Systems
{
    /// <summary>Frame cap when <see cref="VSync"/> is off (VSync makes Unity ignore targetFrameRate).</summary>
    public const int TargetFps = 120;

    private const string VSyncKey = "video.vsync";

    /// <summary>
    /// On: frames follow the monitor refresh rate (smoothest motion, no tearing, FPS = refresh rate).
    /// Off: capped at <see cref="TargetFps"/>; on a monitor that is not 120 Hz frames reach the screen
    /// unevenly, which looks like stutter while things move. Saved in PlayerPrefs (Settings menu).
    /// </summary>
    public static bool VSync
    {
        get => PlayerPrefs.GetInt(VSyncKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(VSyncKey, value ? 1 : 0);
            ApplyFrameRate();
        }
    }

    private static void ApplyFrameRate()
    {
        bool vsync = VSync;
        QualitySettings.vSyncCount = vsync ? 1 : 0;
        Application.targetFrameRate = vsync ? -1 : TargetFps;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        ApplyFrameRate();
        // After a slow frame, run at most 5 catch-up physics steps instead of 16 (default 0.33 s),
        // so one hitch does not snowball into several.
        Time.maximumDeltaTime = 0.1f;

        var go = new GameObject("[Systems]");
        Object.DontDestroyOnLoad(go);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        go.AddComponent<FrameStats>();
#endif
        go.AddComponent<AudioManager>();
        go.AddComponent<ScreenFader>();
        go.AddComponent<SceneLoader>();
        go.AddComponent<DialogueRunner>();
        go.AddComponent<OverworldMenu>();
        go.AddComponent<SaveMenu>();
        go.AddComponent<SettingsMenu>();
        go.AddComponent<PauseMenu>();
        go.AddComponent<PlayTimeCounter>();
    }
}
