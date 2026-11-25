using UnityEngine;

/// <summary>
/// Small pixel-art fire built at runtime: a dense flame layer (short-lived, bright squares at the
/// base) plus a sparse ember layer (1 px sparks that drift higher). Used by campfires, lamp pillars
/// and the player's torch. <see cref="Create"/> is safe to call from another Awake and from editor
/// scene builders (the systems themselves are built on Awake at play time).
///
/// Sorting: the system copies the sorting layer / order of the parent's SpriteRenderer and keeps its
/// transform just in front of the parent's pivot, so the Y sort ("Objects" layer, feet pivot) treats
/// the fire like the object it belongs to: the player standing in front of a campfire covers it,
/// standing behind it does not. The emitter offset is applied to the shape instead of the transform.
/// </summary>
public class FireParticles : MonoBehaviour
{
    /// <summary>Matches the Pixel Perfect Camera / sprite PPU.</summary>
    private const float PixelsPerUnit = 20f;

    /// <summary>How far (local units) the system sits in front of the parent's pivot for the Y sort.</summary>
    private const float SortBias = 0.01f;

    [SerializeField] private float rate = 14f;
    [Tooltip("Fallback when the parent has no SpriteRenderer to copy the sorting from.")]
    [SerializeField] private int sortingOrder = 0;
    [SerializeField] private string sortingLayer = "Objects";
    [SerializeField] private float particleSize = 2f / PixelsPerUnit;
    [SerializeField] private float riseSpeed = 0.8f;
    [Tooltip("World simulation: particles stay behind when the fire moves (player torch).")]
    [SerializeField] private bool worldSpace;
    [SerializeField] private bool embers = true;

    private ParticleSystem ps;

    /// <summary>
    /// Adds a fire child under <paramref name="parent"/>. <paramref name="offset"/> is where the
    /// flames start (parent space), <paramref name="scale"/> the size multiplier (on top of the
    /// parent's scale), <paramref name="rate"/> flame particles per second.
    /// </summary>
    public static FireParticles Create(Transform parent, Vector2 offset, float scale, float rate, bool worldSpace = false)
    {
        var go = new GameObject("FireParticles");
        go.SetActive(false); // let the fields below be set before Awake builds the system
        go.transform.SetParent(parent, false);
        go.transform.localPosition = offset;
        go.transform.localScale = Vector3.one * scale;

        var fire = go.AddComponent<FireParticles>();
        fire.rate = rate;
        fire.worldSpace = worldSpace;

        go.SetActive(true);
        return fire;
    }

    /// <summary>
    /// Turns the fire on or off. Off lets the live particles fade out naturally, unless
    /// <paramref name="instant"/> is set (e.g. the initial state).
    /// </summary>
    public void SetOn(bool on, bool instant = false)
    {
        if (ps == null) return;
        if (on)
        {
            if (!ps.isEmitting) ps.Play(true);
        }
        else if (instant)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        else if (ps.isEmitting)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void Awake()
    {
        // Move the emitter offset from the transform to the shape, so the transform (= sort point)
        // stays at the parent's pivot. Done here so scenes built before this change also sort right.
        Vector3 anchor = transform.localPosition;
        Vector3 scale = transform.localScale;
        transform.localPosition = new Vector3(anchor.x, -SortBias, anchor.z);
        Vector3 emitterOffset = new Vector3(0f, SafeDiv(anchor.y + SortBias, scale.y), 0f);

        var parentRenderer = transform.parent != null ? transform.parent.GetComponent<SpriteRenderer>() : null;
        string layer = parentRenderer != null ? parentRenderer.sortingLayerName : sortingLayer;
        int order = parentRenderer != null ? parentRenderer.sortingOrder : sortingOrder;

        ps = GetComponent<ParticleSystem>();
        if (ps == null) ps = gameObject.AddComponent<ParticleSystem>();
        BuildFlames(ps, emitterOffset);
        Configure(GetComponent<ParticleSystemRenderer>(), layer, order);

        if (embers)
        {
            var emberGo = new GameObject("Embers");
            emberGo.transform.SetParent(transform, false);
            var emberPs = emberGo.AddComponent<ParticleSystem>();
            BuildEmbers(emberPs, emitterOffset);
            Configure(emberGo.GetComponent<ParticleSystemRenderer>(), layer, order);
        }

        ps.Play(true);
    }

    private void BuildFlames(ParticleSystem system, Vector3 emitterOffset)
    {
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = system.main;
        SetupMain(main);
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
        main.startSize = new ParticleSystem.MinMaxCurve(particleSize * 0.8f, particleSize * 1.5f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 0.85f), new Color(1f, 0.8f, 0.5f));
        main.maxParticles = 60;

        var emission = system.emission;
        emission.rateOverTime = rate;

        var shape = system.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.position = emitterOffset;
        shape.scale = new Vector3(0.14f, 0.02f, 0f);

        var velocity = system.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.12f, 0.12f);
        velocity.y = new ParticleSystem.MinMaxCurve(riseSpeed * 0.6f, riseSpeed);
        velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var color = system.colorOverLifetime;
        color.enabled = true;
        color.color = new ParticleSystem.MinMaxGradient(Gradient(
            new[] { (new Color(1f, 0.95f, 0.6f), 0f), (new Color(1f, 0.55f, 0.12f), 0.45f), (new Color(0.7f, 0.15f, 0.04f), 1f) },
            new[] { (1f, 0f), (0.9f, 0.6f), (0f, 1f) }));

        var size = system.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.2f));

        var noise = system.noise;
        noise.enabled = true;
        noise.strength = 0.1f;
        noise.frequency = 1.5f;
        noise.scrollSpeed = 0.5f;
    }

    private void BuildEmbers(ParticleSystem system, Vector3 emitterOffset)
    {
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = system.main;
        SetupMain(main);
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.6f);
        // Whole pixels on screen (at least one), whatever the hierarchy scale: sub-pixel sparks
        // would blink in and out under the Pixel Perfect Camera.
        float worldScale = Mathf.Max(0.01f, Mathf.Abs(system.transform.lossyScale.y));
        main.startSize = Mathf.Max(1f, Mathf.Round(worldScale)) / PixelsPerUnit / worldScale;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.4f), new Color(1f, 0.5f, 0.15f));
        main.maxParticles = 20;

        var emission = system.emission;
        emission.rateOverTime = Mathf.Max(1f, rate * 0.2f);

        var shape = system.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.position = emitterOffset + new Vector3(0f, 0.05f, 0f);
        shape.scale = new Vector3(0.12f, 0.04f, 0f);

        var velocity = system.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f);
        velocity.y = new ParticleSystem.MinMaxCurve(riseSpeed * 0.5f, riseSpeed * 1.1f);
        velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var color = system.colorOverLifetime;
        color.enabled = true;
        color.color = new ParticleSystem.MinMaxGradient(Gradient(
            new[] { (new Color(1f, 0.9f, 0.5f), 0f), (new Color(1f, 0.45f, 0.1f), 0.5f), (new Color(0.5f, 0.1f, 0.05f), 1f) },
            new[] { (1f, 0f), (1f, 0.7f), (0f, 1f) }));

        // Embers wander more than flames: a slow, strong noise makes them drift sideways.
        var noise = system.noise;
        noise.enabled = true;
        noise.strength = 0.35f;
        noise.frequency = 0.8f;
        noise.scrollSpeed = 0.3f;
    }

    private void SetupMain(ParticleSystem.MainModule main)
    {
        main.loop = true;
        main.prewarm = true; // already burning when the scene fades in
        main.playOnAwake = false;
        main.duration = 1f;
        main.startSpeed = 0f; // a box emits along Z (invisible in 2D); motion comes from velocityOverLifetime
        main.simulationSpace = worldSpace ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
    }

    private static void Configure(ParticleSystemRenderer renderer, string layer, int order)
    {
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.alignment = ParticleSystemRenderSpace.View;
        renderer.sortingLayerName = layer;
        renderer.sortingOrder = order;
        var material = FireMaterial();
        if (material != null) renderer.sharedMaterial = material;
    }

    private static float SafeDiv(float a, float b) => Mathf.Abs(b) > 0.0001f ? a / b : a;

    private static Gradient Gradient((Color color, float time)[] colors, (float alpha, float time)[] alphas)
    {
        var colorKeys = new GradientColorKey[colors.Length];
        for (int i = 0; i < colors.Length; i++) colorKeys[i] = new GradientColorKey(colors[i].color, colors[i].time);
        var alphaKeys = new GradientAlphaKey[alphas.Length];
        for (int i = 0; i < alphas.Length; i++) alphaKeys[i] = new GradientAlphaKey(alphas[i].alpha, alphas[i].time);
        var gradient = new Gradient();
        gradient.SetKeys(colorKeys, alphaKeys);
        return gradient;
    }

    private static Material fireMaterial;
    private static Texture2D fireTexture;

    /// <summary>Unlit sprite material: the fire stays bright inside dark rooms (Light2D does not dim it).</summary>
    private static Material FireMaterial()
    {
        if (fireMaterial != null) return fireMaterial;
        var shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Transparent");
        if (shader == null) return null;
        fireMaterial = new Material(shader) { name = "FireParticles (runtime)", mainTexture = FireTexture() };
        return fireMaterial;
    }

    /// <summary>
    /// Solid white square. Particles are only 1–4 screen pixels, so a soft texture would just be
    /// point-sampled into a random dim texel; a solid square gives crisp pixel-art sparks.
    /// </summary>
    private static Texture2D FireTexture()
    {
        if (fireTexture != null) return fireTexture;
        const int size = 4;
        fireTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "FireParticles (runtime)",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
        };
        var pixels = new Color32[size * size];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
        fireTexture.SetPixels32(pixels);
        fireTexture.Apply();
        return fireTexture;
    }
}
