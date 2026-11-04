using TMPro;
using UnityEngine;

/// <summary>
/// Title screen (scene MainMenu): game title, the save slot summary and
///   Tiếp tục (gray without a save) / Trò chơi mới / Cài đặt / Thoát.
/// A new game over an existing save asks first, then deletes the save so a Game Over can never
/// send the new run back to the old one's campfire.
/// </summary>
public class MainMenuScreen : MonoBehaviour
{
    public const string SceneName = "MainMenu";

    private enum Option
    {
        Continue,
        NewGame,
        Settings,
        Quit,
    }

    private static readonly string[] OptionLabels = { "Tiếp tục", "Trò chơi mới", "Cài đặt", "Thoát" };

    [SerializeField] private string firstScene = "Ruins_L01";

    private RectTransform saveBox;
    private TextMeshProUGUI saveHeader, saveLocation;
    private MenuList options;
    private ConfirmBox confirm;

    private SaveData save;
    private bool starting;
    private int ignoreFrame = -1;

    private void Start()
    {
        Time.timeScale = 1f;
        save = SaveSystem.Peek();
        Build();
        options.IsEnabled = i => (Option)i != Option.Continue || save != null;
        options.Index = (int)(save != null ? Option.Continue : Option.NewGame);
        Render();
    }

    private void Update()
    {
        if (starting || SettingsMenu.Instance.IsOpen || Time.frameCount == ignoreFrame) return;
        if (SceneLoader.Instance == null || SceneLoader.Instance.IsBusy) return;
        if (confirm.IsOpen)
        {
            confirm.Tick();
            return;
        }

        if (options.Navigate()) Render();
        if (!GameInput.InteractPressed || !options.CurrentEnabled) return;

        AudioManager.Play(Sfx.MenuSelect);
        switch ((Option)options.Index)
        {
            case Option.Continue:
                Continue();
                break;
            case Option.NewGame:
                if (!SaveSystem.HasSave) StartNewGame();
                else confirm.Open("Bắt đầu trò chơi mới?\nDữ liệu đã lưu sẽ bị xoá.", yes =>
                {
                    if (!yes) return;
                    SaveSystem.Delete();
                    StartNewGame();
                });
                break;
            case Option.Settings:
                SettingsMenu.Instance.Open(() => ignoreFrame = Time.frameCount);
                break;
            case Option.Quit:
                Quit();
                break;
        }
    }

    private void Continue()
    {
        if (!SaveSystem.TryLoad(out var data))
        {
            save = null; // unreadable file: Peek() said so too, but it may have changed meanwhile
            Render();
            return;
        }
        starting = true;
        SceneLoader.Instance.LoadScene(data.scene, data.spawnId);
    }

    private void StartNewGame()
    {
        GameState.NewGame();
        starting = true;
        SceneLoader.Instance.LoadScene(firstScene);
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void Render()
    {
        saveBox.gameObject.SetActive(save != null);
        if (save != null)
        {
            saveHeader.text = $"{save.player.name}<pos=45%>LV {save.player.level}<pos=75%>{GameState.FormatPlayTime(save.playTime)}";
            saveLocation.text = save.locationName;
        }
        options.Render();
    }

    private void Build()
    {
        var canvas = UIFactory.CreateCanvas("MainMenuCanvas", transform, 50);
        var root = UIFactory.CreateCentered("MainMenu", canvas, new Vector2(320f, 240f));
        UIFactory.CreateBackdrop(root);

        UIFactory.FitOneLine(UIFactory.CreateText("Title", root, new Vector2(10f, 26f), new Vector2(300f, 40f), UIFactory.HugeText, Color.white, TextAlignmentOptions.Top))
            .text = "FINAL GEM";
        UIFactory.CreateText("Subtitle", root, new Vector2(0f, 68f), new Vector2(320f, 14f), UIFactory.SmallText, UIFactory.Yellow, TextAlignmentOptions.Top)
            .text = "~ Tàn tích ~";

        // Box border is the parent of the fill CreateBox returns.
        var fill = UIFactory.CreateBox("SaveSlot", root, new Vector2(40f, 90f), new Vector2(240f, 42f));
        saveBox = (RectTransform)fill.parent;
        saveHeader = UIFactory.CreateText("Header", fill, new Vector2(10f, 5f), new Vector2(214f, 14f), UIFactory.SmallText, Color.white);
        saveLocation = UIFactory.FitOneLine(UIFactory.CreateText("Location", fill, new Vector2(10f, 20f), new Vector2(214f, 14f), UIFactory.SmallText, UIFactory.Gray));

        options = new MenuList(root, MenuList.Layout(new Vector2(112f, 146f), new Vector2(0f, 16f), OptionLabels.Length), 120f, 1, OptionLabels);

        UIFactory.CreateText("Hint", root, new Vector2(0f, 222f), new Vector2(320f, 14f), UIFactory.SmallText, UIFactory.Gray, TextAlignmentOptions.Top)
            .text = "↑↓ chọn    Z xác nhận";

        confirm = new ConfirmBox(canvas);
    }
}
