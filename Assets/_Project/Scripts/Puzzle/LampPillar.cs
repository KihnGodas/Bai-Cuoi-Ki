using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Lamp on a stone pillar. Z with a burning <see cref="PlayerTorch"/> lights it for good (signal
/// on, saved with <see cref="flagId"/>); Z on a lit lamp relights the torch. A lit lamp lights
/// the area around it in a <see cref="DarkZone"/>.
/// </summary>
public class LampPillar : SignalSource, IInteractable
{
    [Tooltip("Unique id (e.g. 'L05_Lamp1') so the lamp stays lit after a save.")]
    [SerializeField] private string flagId;
    [Tooltip("Flame sprite shown while lit.")]
    [SerializeField] private GameObject flame;
    [SerializeField] private Vector2 lightOffset = new Vector2(0f, 2.2f);
    [SerializeField] private float lightRadius = 3f;

    private Light2D lamp;

    protected override void Awake()
    {
        base.Awake();
        var go = new GameObject("LampLight");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = lightOffset;
        lamp = go.AddComponent<Light2D>();
        lamp.lightType = Light2D.LightType.Point;
        lamp.color = new Color(1f, 0.8f, 0.5f);
        lamp.pointLightInnerRadius = 0.3f;
        lamp.pointLightOuterRadius = lightRadius;
        lamp.falloffIntensity = 0.6f;

        if (flame != null && flame.GetComponentInChildren<FireParticles>(true) == null)
            FireParticles.Create(flame.transform, Vector2.zero, 0.7f, 9f);
    }

    private void Start()
    {
        if (GameState.HasFlag(flagId)) SetOn(true);
        Refresh();
    }

    public void Interact(PlayerController player)
    {
        if (IsOn)
        {
            PlayerTorch.Relight();
            AudioManager.Play(Sfx.Ignite);
            DialogueRunner.Instance.Play(new[] { "* (Bạn thắp lại ngọn đuốc từ ngọn lửa của trụ đèn.)" });
            return;
        }
        if (!PlayerTorch.IsLit)
        {
            DialogueRunner.Instance.Play(new[] { "* Một trụ đèn cũ.\n* Nó cần lửa để thắp sáng." });
            return;
        }

        GameState.SetFlag(flagId);
        AudioManager.Play(Sfx.Ignite);
        SetOn(true);
        Refresh();
        DialogueRunner.Instance.Play(new[] { "* (Bạn thắp sáng trụ đèn.)" });
    }

    // Only adds light inside a dark room, so a lit lamp does not over-brighten a normal one.
    private void Update() => lamp.enabled = IsOn && PlayerTorch.InDarkness;

    private void Refresh()
    {
        if (flame != null) flame.SetActive(IsOn);
    }
}
