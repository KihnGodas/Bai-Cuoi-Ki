using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Esc pauses the overworld (when the player is free to move) or a battle:
///   Tiếp tục / Cài đặt / Về menu chính (asks first: progress since the last campfire is lost).
/// Time stops (timeScale 0) and the battle input map is disabled while it is open. Leaving for the
/// main menu keeps time stopped until the menu scene has loaded, so a battle cannot go on meanwhile.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    private enum Option
    {
        Resume,
        Settings,
        MainMenu,
    }

    private static readonly string[] OptionLabels = { "Tiếp tục", "Cài đặt", "Về menu chính" };

    private RectTransform root;
    private UIPanelAnim rootAnim, boxAnim; // backdrop fades, box drops from above
    private TextMeshProUGUI info;
    private MenuList options;
    private ConfirmBox confirm;

    private bool inBattle;
    private bool leaving;
    private int ignoreFrame = -1;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        Build();
        rootAnim.HideInstant();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void Update()
    {
        if (!IsOpen)
        {
            if (GameInput.PausePressed && CanOpen(out bool battle)) Open(battle);
            return;
        }
        if (leaving || SettingsMenu.Instance.IsOpen || Time.frameCount == ignoreFrame) return;
        if (confirm.IsOpen)
        {
            confirm.Tick();
            return;
        }

        if (GameInput.CancelPressed || GameInput.PausePressed)
        {
            Resume();
            return;
        }
        if (options.Navigate()) Render();
        if (!GameInput.InteractPressed) return;

        AudioManager.Play(Sfx.MenuSelect);
        switch ((Option)options.Index)
        {
            case Option.Resume:
                Resume();
                break;
            case Option.Settings:
                SettingsMenu.Instance.Open(() => ignoreFrame = Time.frameCount);
                break;
            case Option.MainMenu:
                confirm.Open("Về menu chính?\nTiến trình từ lần lưu cuối sẽ mất.", yes =>
                {
                    if (yes) LeaveToMainMenu();
                });
                break;
        }
    }

    /// <summary>Overworld: only while the player could move (no dialogue, menu, fade). Battle: until it is won / lost.</summary>
    private static bool CanOpen(out bool battle)
    {
        battle = false;
        if (SceneLoader.Instance == null || SceneLoader.Instance.IsBusy) return false;

        var manager = FindFirstObjectByType<BattleManager>();
        if (manager != null)
        {
            battle = true;
            return manager.Current != BattleManager.State.Victory && manager.Current != BattleManager.State.GameOver;
        }
        return !GameInput.IsBlocked && FindFirstObjectByType<PlayerController>() != null;
    }

    private void Open(bool battle)
    {
        inBattle = battle;
        IsOpen = true;
        ignoreFrame = Time.frameCount;
        Time.timeScale = 0f;
        GameInput.Lock(this);
        if (inBattle) BattleInput.SetPaused(true);
        AudioManager.Play(Sfx.MenuMove);

        options.Reset();
        rootAnim.Show();
        boxAnim.HideInstant();
        boxAnim.Show();
        Render();
    }

    private void Resume()
    {
        AudioManager.Play(Sfx.MenuMove);
        Close();
    }

    private void Close()
    {
        IsOpen = false;
        boxAnim.Hide();
        rootAnim.Hide();
        Time.timeScale = 1f;
        if (inBattle) BattleInput.SetPaused(false);
        GameInput.Unlock(this);
    }

    private void LeaveToMainMenu()
    {
        leaving = true;
        rootAnim.HideInstant();
        SceneLoader.Instance.LoadScene(MainMenuScreen.SceneName);
        if (SceneLoader.Instance.IsBusy)
        {
            if (inBattle) BattleContext.End();
            return;
        }

        // The menu scene could not be loaded (not in Build Settings): do not stay frozen.
        leaving = false;
        Close();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!leaving) return;
        leaving = false;
        Close();
    }

    private void Render()
    {
        var p = GameState.Player;
        info.text = $"{p.name}<pos=45%>LV {p.level}<pos=72%>{GameState.FormatPlayTime(GameState.PlayTime)}\n" +
                    $"HP {p.hp} / {p.MaxHP}<pos=45%>G {p.gold}";
        options.Render();
    }

    private void Build()
    {
        var canvas = UIFactory.CreateCanvas("PauseCanvas", transform, 105);
        root = UIFactory.CreateCentered("Pause", canvas, new Vector2(320f, 240f));
        UIFactory.CreateBackdrop(root, 0.6f);
        var box = UIFactory.CreateBox("Box", root, new Vector2(50f, 58f), new Vector2(220f, 124f));
        rootAnim = UIPanelAnim.Add(root, UIPanelAnim.Style.Fade, 0.15f);
        boxAnim = UIPanelAnim.Add((RectTransform)box.parent, UIPanelAnim.Style.Drop, 0.25f, 40f);

        UIFactory.CreateText("Title", box, new Vector2(0f, 6f), new Vector2(214f, 20f), UIFactory.TitleText, UIFactory.Yellow, TextAlignmentOptions.Top)
            .text = "TẠM DỪNG";
        info = UIFactory.CreateText("Info", box, new Vector2(12f, 32f), new Vector2(190f, 26f), UIFactory.SmallText, UIFactory.Gray);
        options = new MenuList(box, MenuList.Layout(new Vector2(60f, 66f), new Vector2(0f, 15f), OptionLabels.Length), 140f, 1, OptionLabels);
        confirm = new ConfirmBox(canvas);
    }
}
