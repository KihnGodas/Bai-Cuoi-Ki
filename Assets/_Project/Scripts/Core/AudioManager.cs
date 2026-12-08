using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

/// <summary>Sound effects. Each one is the clip Resources/Audio/SFX/&lt;name&gt; (any audio format).</summary>
public enum Sfx
{
    Blip,
    MenuMove,
    MenuSelect,
    Encounter,
    Hurt,
    Slash,
    EnemyHit,
    Dust,
    Spare,
    Flee,
    Heal,
    LevelUp,
    Save,
    Item,
    Push,
    Thud,
    Crack,
    Collapse,
    Ignite,
    Door,
    Click,
    Relic,
    Solved,
    HeartBreak,
}

/// <summary>Music tracks. Each one is the looping clip Resources/Audio/Music/&lt;name&gt;.</summary>
public enum Music
{
    None,
    Menu,
    Ruins,
    Battle,
    MiniBoss,
    Boss,
    GameOver,
    End,
}

/// <summary>
/// Plays music (one looping track, cross-faded when it changes) and sound effects. Lives on
/// [Systems]. Each scene's track is picked on load (<see cref="MusicFor"/>); the Battle scene's
/// comes from its enemies. Volumes are saved in PlayerPrefs.
/// A missing clip is skipped (with one warning), so real audio can replace the placeholders from
/// menu 27 one file at a time: same name, any format.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public const string SfxFolder = "Audio/SFX/";
    public const string MusicFolder = "Audio/Music/";
    private const string MixerPath = "Audio/GameMixer";
    private const string MusicParam = "MusicVolume";
    private const string SfxParam = "SfxVolume";
    private const string MusicVolumeKey = "audio.music";
    private const string SfxVolumeKey = "audio.sfx";
    private const float FadeTime = 0.5f;
    private const float MinRepeat = 0.03f; // the same SFX twice within this is played once
    private const float MinDecibels = -80f;

    public static AudioManager Instance { get; private set; }

    private static float musicVolume = 0.7f;
    private static float sfxVolume = 0.8f;

    private AudioSource musicSource, sfxSource, blipSource;
    private AudioMixer mixer;
    private AudioMixerGroup musicGroup, sfxGroup;
    private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    private readonly Dictionary<Music, float> resumeTime = new Dictionary<Music, float>();
    private readonly Dictionary<Sfx, float> lastPlayed = new Dictionary<Sfx, float>();
    private Music current; // the track asked for
    private Music playing; // the track in musicSource (differs from current during a fade)
    private float fadeLevel = 1f;
    private Coroutine fade;

    public static float MusicVolume
    {
        get => musicVolume;
        set
        {
            musicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
            if (Instance != null) Instance.ApplyVolumes();
        }
    }

    public static float SfxVolume
    {
        get => sfxVolume;
        set
        {
            sfxVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
            if (Instance != null) Instance.ApplyVolumes();
        }
    }

    public static void Play(Sfx sfx)
    {
        if (Instance != null) Instance.PlaySfx(sfx);
    }

    public static void PlayMusic(Music music)
    {
        if (Instance != null) Instance.SwitchTo(music, FadeTime);
    }

    public static void StopMusic(float fadeTime = FadeTime)
    {
        if (Instance != null) Instance.SwitchTo(Music.None, fadeTime);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, musicVolume);
        sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, sfxVolume);
        LoadMixer();
        musicSource = CreateSource(true, musicGroup);
        sfxSource = CreateSource(false, sfxGroup);
        blipSource = CreateSource(false, sfxGroup);
        ApplyVolumes();

        // Load every SFX now so the first play of each one does not hitch.
        foreach (Sfx s in Enum.GetValues(typeof(Sfx))) Clip(SfxFolder, s.ToString());

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    private void LoadMixer()
    {
        mixer = Resources.Load<AudioMixer>(MixerPath);
        if (mixer == null) return;
        musicGroup = Group("Music");
        sfxGroup = Group("SFX");
        if (musicGroup == null || sfxGroup == null)
        {
            Debug.LogWarning("[AudioManager] GameMixer thiếu group Music/SFX; dùng âm lượng trực tiếp.");
            mixer = null;
        }
    }

    private AudioMixerGroup Group(string name)
    {
        var groups = mixer.FindMatchingGroups(name);
        return groups.Length > 0 ? groups[0] : null;
    }

    private bool HasMixer => mixer != null && musicGroup != null && sfxGroup != null;

    private AudioSource CreateSource(bool loop, AudioMixerGroup group)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.loop = loop;
        s.spatialBlend = 0f;
        s.outputAudioMixerGroup = group;
        return s;
    }

    private void ApplyVolumes()
    {
        if (HasMixer
            && mixer.SetFloat(MusicParam, ToDecibels(musicVolume))
            && mixer.SetFloat(SfxParam, ToDecibels(sfxVolume)))
        {
            musicSource.volume = fadeLevel; // the fade stays on the source; the base level is the mixer's
            return;
        }
        musicSource.volume = musicVolume * fadeLevel;
        sfxSource.volume = sfxVolume;
        blipSource.volume = sfxVolume;
    }

    /// <summary>0..1 slider value to mixer decibels, so half the slider sounds like half.</summary>
    private static float ToDecibels(float volume) => volume <= 0.0001f ? MinDecibels : Mathf.Log10(volume) * 20f;

    // ---------------------------------------------------------------- Music

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        var music = MusicFor(scene.name);
        if (music.HasValue) SwitchTo(music.Value, FadeTime);
    }

    /// <summary>Track for a scene; null keeps what is playing (Boot, Battle: the battle picks its own).</summary>
    private static Music? MusicFor(string sceneName)
    {
        if (sceneName == "MainMenu") return Music.Menu;
        if (sceneName == "Demo_End") return Music.End;
        if (sceneName.StartsWith("Ruins_") || sceneName == "Puzzle_Test") return Music.Ruins;
        return null;
    }

    /// <summary>Overworld tracks continue where they stopped (e.g. after a battle); others restart.</summary>
    private static bool Resumes(Music music) => music == Music.Ruins || music == Music.Menu;

    private void SwitchTo(Music music, float fadeTime)
    {
        if (music == current && (music == Music.None || musicSource.isPlaying)) return;
        current = music;
        if (fade != null) StopCoroutine(fade);
        fade = StartCoroutine(SwitchRoutine(music, fadeTime));
    }

    private IEnumerator SwitchRoutine(Music music, float fadeTime)
    {
        if (musicSource.isPlaying) yield return FadeTo(0f, fadeTime);
        if (playing != Music.None && musicSource.isPlaying) resumeTime[playing] = musicSource.time;
        musicSource.Stop();
        playing = Music.None;
        if (music == Music.None)
        {
            fade = null;
            yield break;
        }

        var clip = Clip(MusicFolder, music.ToString());
        if (clip == null)
        {
            fade = null;
            yield break;
        }
        musicSource.clip = clip;
        musicSource.time = Resumes(music) && resumeTime.TryGetValue(music, out var t) && t < clip.length ? t : 0f;
        musicSource.Play();
        playing = music;
        yield return FadeTo(1f, fadeTime * 0.5f);
        fade = null;
    }

    private IEnumerator FadeTo(float target, float time)
    {
        float from = fadeLevel;
        for (float t = 0f; t < time; t += Time.unscaledDeltaTime)
        {
            fadeLevel = Mathf.Lerp(from, target, t / time);
            ApplyVolumes();
            yield return null;
        }
        fadeLevel = target;
        ApplyVolumes();
    }

    // ---------------------------------------------------------------- SFX

    private void PlaySfx(Sfx sfx)
    {
        var clip = Clip(SfxFolder, sfx.ToString());
        if (clip == null) return;
        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(sfx, out var last) && now - last < MinRepeat) return;
        lastPlayed[sfx] = now;

        if (sfx == Sfx.Blip)
        {
            // Text blips restart instead of stacking up.
            blipSource.clip = clip;
            blipSource.Play();
        }
        else
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    private AudioClip Clip(string folder, string clipName)
    {
        string path = folder + clipName;
        if (clips.TryGetValue(path, out var clip)) return clip;
        clip = Resources.Load<AudioClip>(path);
        if (clip == null) Debug.LogWarning($"[AudioManager] Thiếu âm thanh Resources/{path} (chạy menu 27 để tạo âm thanh tạm).");
        clips[path] = clip;
        return clip;
    }
}
