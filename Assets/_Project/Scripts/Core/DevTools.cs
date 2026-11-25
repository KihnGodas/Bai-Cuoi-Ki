#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor-only playtest helpers (Phase 7). The whole file is stripped from player builds,
/// so no dev key or cheat can ever reach the .exe.
///
/// F1 overlay · H heal · G god (keeps HP topped) · R restart level · M mark encounters resolved
/// I add test items · B open the debug battle · 1..9 / 0 warp to Ruins L01..L10
/// </summary>
public class DevTools : MonoBehaviour
{
    private static DevTools instance;
    private static readonly string[] Levels =
    {
        "Ruins_L01", "Ruins_L02", "Ruins_L03", "Ruins_L04", "Ruins_L05",
        "Ruins_L06", "Ruins_L07", "Ruins_L08", "Ruins_L09", "Ruins_L10",
    };

    private bool show = true;
    private bool god;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null) return;
        var go = new GameObject("[DevTools]");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<DevTools>();
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.f1Key.wasPressedThisFrame) show = !show;
        if (kb.hKey.wasPressedThisFrame) Heal();
        if (kb.gKey.wasPressedThisFrame) god = !god;
        if (kb.rKey.wasPressedThisFrame) Reload();
        if (kb.mKey.wasPressedThisFrame) ResolveEncounters();
        if (kb.iKey.wasPressedThisFrame) AddItems();
        if (kb.bKey.wasPressedThisFrame) Warp("Battle");

        if (kb.digit1Key.wasPressedThisFrame) Warp(Levels[0]);
        if (kb.digit2Key.wasPressedThisFrame) Warp(Levels[1]);
        if (kb.digit3Key.wasPressedThisFrame) Warp(Levels[2]);
        if (kb.digit4Key.wasPressedThisFrame) Warp(Levels[3]);
        if (kb.digit5Key.wasPressedThisFrame) Warp(Levels[4]);
        if (kb.digit6Key.wasPressedThisFrame) Warp(Levels[5]);
        if (kb.digit7Key.wasPressedThisFrame) Warp(Levels[6]);
        if (kb.digit8Key.wasPressedThisFrame) Warp(Levels[7]);
        if (kb.digit9Key.wasPressedThisFrame) Warp(Levels[8]);
        if (kb.digit0Key.wasPressedThisFrame) Warp(Levels[9]);
    }

    private void LateUpdate()
    {
        if (god && GameState.Player != null && GameState.Player.hp < GameState.Player.MaxHP)
        {
            GameState.Player.HealFull();
        }
    }

    private static void Heal()
    {
        if (GameState.Player == null) return;
        GameState.Player.HealFull();
        Debug.Log("[DevTools] Healed to full HP.");
    }

    private void Reload()
    {
        string scene = SceneManager.GetActiveScene().name;
        if (scene == "Battle") scene = BattleContext.ReturnScene;
        if (string.IsNullOrEmpty(scene)) scene = Levels[0];
        Warp(scene);
    }

    private static void ResolveEncounters()
    {
        var triggers = FindObjectsByType<EncounterTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var trigger in triggers)
        {
            var encounter = trigger.Encounter;
            if (encounter == null || string.IsNullOrEmpty(encounter.id)) continue;
            GameState.SetOutcome(encounter.id, EncounterOutcome.Spared, encounter.countsTowardMemory);
            trigger.gameObject.SetActive(false);
        }
        Debug.Log($"[DevTools] Marked {triggers.Length} encounter(s) as spared.");
    }

    private static void AddItems()
    {
        if (GameState.Inventory == null) return;
        string[] ids = { "rock_candy", "crystal_heart", "ancient_cookie" };
        foreach (var id in ids)
        {
            var item = ItemDatabase.Get(id);
            if (item != null) GameState.Inventory.Add(item);
        }
        Debug.Log("[DevTools] Added test items.");
    }

    private static void Warp(string scene)
    {
        if (string.IsNullOrEmpty(scene)) return;
        var loader = SceneLoader.Instance;
        if (loader != null && !loader.IsBusy)
        {
            loader.LoadScene(scene);
            return;
        }
        SceneManager.LoadScene(scene);
    }

    private void OnGUI()
    {
        if (!show) return;

        var player = GameState.Player;
        string info = player == null
            ? "No player state"
            : $"LV {player.level}  HP {player.hp}/{player.MaxHP}  AT {player.Attack}  DF {player.Defense}\n" +
              $"EXP {player.exp}  Gold {player.gold}  Bag {GameState.Inventory?.Count ?? 0}/{Inventory.Capacity}";

        GUI.Box(new Rect(8f, 8f, 330f, 150f), "DEV TOOLS (F1 hide)");
        GUI.Label(new Rect(18f, 34f, 310f, 50f),
            $"Scene: {SceneManager.GetActiveScene().name}   God: {(god ? "ON" : "off")}\n{info}");
        GUI.Label(new Rect(18f, 94f, 310f, 60f),
            "H heal · G god · R restart · M skip fights\nI items · B debug battle · 1-9/0 warp L01-L10");
    }
}
#endif
