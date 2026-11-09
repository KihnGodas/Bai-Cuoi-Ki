using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Settings box, opened from the main menu or the pause menu:
///   Nhạc / Hiệu ứng (volume bars, ←→ by 10 %), Toàn màn hình, VSync, Quay lại.
/// Volumes live in <see cref="AudioManager"/>, VSync in <see cref="Systems"/> (both PlayerPrefs);
/// Unity remembers full screen itself. X / Esc closes.
/// </summary>
public class SettingsMenu : MonoBehaviour
{
    public static SettingsMenu Instance { get; private set; }

    private enum Row
    {
        Music,
        Sfx,
        Fullscreen,
        VSync,
        Back,
    }

    private static readonly string[] RowLabels = { "Nhạc", "Hiệu ứng", "Toàn màn hình", "VSync", "Quay lại" };
    private const float RowY = 28f;
    private const float RowStep = 16f;
    private const float ValueX = 140f;
    private const float VolumeStep = 0.1f;

    private RectTransform root;
    private UIPanelAnim rootAnim, boxAnim; // backdrop fades, box pops
    private MenuList rows;
    private RectTransform musicBar, sfxBar;
    private TextMeshProUGUI musicValue, sfxValue, fullscreenValue, vsyncValue;

    private Action onClosed;
    private int openedFrame;
    private bool fullscreen; // Screen.fullScreen only changes at the end of the frame

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        Build();
        rootAnim.HideInstant();
    }

    public void Open(Action closed = null)
    {
        if (IsOpen) return;
        onClosed = closed;
        rows.Reset();
        fullscreen = Screen.fullScreen;
        IsOpen = true;
        openedFrame = Time.frameCount;
        GameInput.Lock(this);
        rootAnim.Show();
        boxAnim.HideInstant();
        boxAnim.Show();
        Render();
    }

    private void Update()
    {
        if (!IsOpen || Time.frameCount == openedFrame) return;

        if (GameInput.CancelPressed || GameInput.PausePressed)
        {
            Close();
            return;
        }

        bool changed = rows.Navigate();
        var row = (Row)rows.Index;
        int dx = GameInput.NavigatePressed.x;

        if (dx != 0) changed |= Adjust(row, dx);
        if (GameInput.InteractPressed)
        {
            if (row == Row.Back)
            {
                Close();
                return;
            }
            if (row == Row.Fullscreen || row == Row.VSync) changed |= Adjust(row, 1);
        }
        if (changed) Render();
    }

    /// <summary>←→ on a volume, or Z / ←→ on an on/off row. True if a value changed.</summary>
    private bool Adjust(Row row, int direction)
    {
        switch (row)
        {
            case Row.Music:
                return Step(AudioManager.MusicVolume, direction, v => AudioManager.MusicVolume = v);
            case Row.Sfx:
                return Step(AudioManager.SfxVolume, direction, v => AudioManager.SfxVolume = v);
            case Row.Fullscreen:
                fullscreen = !fullscreen;
                Screen.fullScreen = fullscreen;
                break;
            case Row.VSync:
                Systems.VSync = !Systems.VSync;
                break;
            default:
                return false;
        }
        AudioManager.Play(Sfx.MenuSelect);
        return true;
    }

    private static bool Step(float value, int direction, Action<float> set)
    {
        float next = Mathf.Clamp01(Mathf.Round((value + direction * VolumeStep) * 10f) / 10f);
        if (Mathf.Approximately(next, value)) return false;
        set(next);
        AudioManager.Play(Sfx.MenuMove); // played at the new volume, so the player hears the level
        return true;
    }

    private void Close()
    {
        AudioManager.Play(Sfx.MenuMove);
        IsOpen = false;
        boxAnim.Hide();
        rootAnim.Hide();
        GameInput.Unlock(this);
        PlayerPrefs.Save();
        var callback = onClosed;
        onClosed = null;
        callback?.Invoke();
    }

    private void Render()
    {
        rows.Render();
        UIFactory.SetBar(musicBar, AudioManager.MusicVolume);
        UIFactory.SetBar(sfxBar, AudioManager.SfxVolume);
        musicValue.text = Percent(AudioManager.MusicVolume);
        sfxValue.text = Percent(AudioManager.SfxVolume);
        fullscreenValue.text = OnOff(fullscreen);
        vsyncValue.text = OnOff(Systems.VSync);
    }

    private static string Percent(float v) => $"{Mathf.RoundToInt(v * 100f)}%";

    private static string OnOff(bool on) => on ? "Bật" : "<color=#808080>Tắt</color>";

    private void Build()
    {
        var canvas = UIFactory.CreateCanvas("SettingsCanvas", transform, 110);
        root = UIFactory.CreateCentered("Settings", canvas, new Vector2(320f, 240f));
        UIFactory.CreateBackdrop(root, 0.6f);
        var box = UIFactory.CreateBox("Box", root, new Vector2(30f, 52f), new Vector2(260f, 136f));
        rootAnim = UIPanelAnim.Add(root, UIPanelAnim.Style.Fade, 0.12f);
        boxAnim = UIPanelAnim.Add((RectTransform)box.parent, UIPanelAnim.Style.Pop, 0.16f);

        UIFactory.CreateText("Title", box, new Vector2(0f, 6f), new Vector2(254f, 14f), UIFactory.SmallText, UIFactory.Yellow, TextAlignmentOptions.Top)
            .text = "CÀI ĐẶT";
        rows = new MenuList(box, MenuList.Layout(new Vector2(22f, RowY), new Vector2(0f, RowStep), RowLabels.Length), 110f, 1, RowLabels);

        musicBar = UIFactory.CreateBar("MusicBar", box, new Vector2(ValueX, RowY + 3f), new Vector2(64f, 7f), UIFactory.Yellow);
        sfxBar = UIFactory.CreateBar("SfxBar", box, new Vector2(ValueX, RowY + RowStep + 3f), new Vector2(64f, 7f), UIFactory.Yellow);
        musicValue = ValueText("MusicValue", ValueX + 70f, 0);
        sfxValue = ValueText("SfxValue", ValueX + 70f, 1);
        fullscreenValue = ValueText("FullscreenValue", ValueX, 2);
        vsyncValue = ValueText("VSyncValue", ValueX, 3);

        UIFactory.CreateText("Hint", box, new Vector2(0f, 114f), new Vector2(254f, 14f), UIFactory.SmallText, UIFactory.Gray, TextAlignmentOptions.Top)
            .text = "←→ chỉnh    X quay lại";

        TextMeshProUGUI ValueText(string name, float x, int row) =>
            UIFactory.CreateText(name, box, new Vector2(x, RowY + row * RowStep), new Vector2(50f, 14f), UIFactory.SmallText, Color.white);
    }
}
