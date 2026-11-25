using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The torch the girl carries in dark rooms. Lit at a campfire (<see cref="SavePoint.Rested"/>)
/// or a lit <see cref="LampPillar"/>, it burns for <see cref="BurnTime"/> seconds (time only
/// passes while the player can move). Inside a <see cref="DarkZone"/> the scene's Global Light 2D
/// dims and only a small glow around the player remains when the torch is out.
/// Torch time is kept across scenes but not saved (resting at a campfire relights it anyway).
/// Added to the player automatically by the first <see cref="DarkZone"/> it enters.
/// </summary>
public class PlayerTorch : MonoBehaviour
{
    public const float BurnTime = 20f;

    private const float LitRadius = 3.5f;
    private const float GlowRadius = 1.2f;
    private const float DarkIntensity = 0.04f;
    private const float FadeSpeed = 2f;

    /// <summary>Seconds of fire left (0 = out).</summary>
    public static float Remaining { get; private set; }

    public static bool IsLit => Remaining > 0f;

    private static int darkZones;

    private Light2D glow;
    private Light2D globalLight;
    private FireParticles fire;
    private float globalIntensity = 1f;
    private float radius;

    public static bool InDarkness => darkZones > 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        // SavePoint clears its event at SubsystemRegistration, which runs before this.
        Remaining = 0f;
        darkZones = 0;
        SavePoint.Rested += _ => Relight();
    }

    public static PlayerTorch For(PlayerController player)
    {
        return player.TryGetComponent(out PlayerTorch t) ? t : player.gameObject.AddComponent<PlayerTorch>();
    }

    public static void Relight() => Remaining = BurnTime;

    public static void EnterDarkness() => darkZones++;

    public static void ExitDarkness() => darkZones = Mathf.Max(0, darkZones - 1);

    private void Awake()
    {
        var go = new GameObject("TorchLight");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, 0.75f, 0f);
        glow = go.AddComponent<Light2D>();
        glow.lightType = Light2D.LightType.Point;
        glow.color = new Color(1f, 0.85f, 0.6f);
        glow.falloffIntensity = 0.6f;
        glow.pointLightInnerRadius = 0f;
        glow.enabled = false;

        foreach (var l in FindObjectsByType<Light2D>(FindObjectsSortMode.None))
        {
            if (l.lightType != Light2D.LightType.Global) continue;
            globalLight = l;
            globalIntensity = l.intensity;
            break;
        }
        if (globalLight == null) Debug.LogWarning("[PlayerTorch] Scene không có Global Light 2D, vùng tối sẽ không tối.");

        fire = FireParticles.Create(transform, new Vector2(0f, 0.9f), 0.6f, 8f, worldSpace: true);
        fire.SetOn(false, instant: true); // Update turns it on once the player is in a dark room
    }

    private void OnDestroy()
    {
        // The player is destroyed on scene change: forget zones of the old scene.
        darkZones = 0;
    }

    private void Update()
    {
        if (IsLit && !GameInput.IsLocked) Remaining = Mathf.Max(0f, Remaining - Time.deltaTime);

        bool dark = InDarkness;
        if (fire != null) fire.SetOn(IsLit && dark);
        if (globalLight != null)
        {
            float target = dark ? DarkIntensity : globalIntensity;
            globalLight.intensity = Mathf.MoveTowards(globalLight.intensity, target, FadeSpeed * Time.deltaTime);
        }

        float targetRadius = !dark ? 0f : IsLit ? LitRadius : GlowRadius;
        radius = Mathf.MoveTowards(radius, targetRadius, LitRadius * FadeSpeed * Time.deltaTime);
        glow.enabled = radius > 0.01f;
        if (!glow.enabled) return;

        // Gentle flicker while burning; the last 3 seconds flicker hard as a warning.
        float flicker = IsLit ? Mathf.PerlinNoise(Time.time * 6f, 0f) * 0.15f : 0f;
        if (IsLit && Remaining < 3f && Mathf.Repeat(Time.time * 8f, 1f) < 0.3f) flicker += 0.35f;
        glow.pointLightOuterRadius = Mathf.Max(0.1f, radius * (1f - flicker * 0.5f));
        glow.intensity = IsLit ? 1f - flicker * 0.5f : 0.6f;
    }
}
