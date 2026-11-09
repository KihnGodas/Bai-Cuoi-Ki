using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Save dialog opened by a <see cref="SavePoint"/>:
///   NAME   LV n   h:mm
///   Location
///   ♥ Lưu      Quay lại
/// After saving the text turns yellow and shows "Đã lưu."; Z / X closes.
/// </summary>
public class SaveMenu : MonoBehaviour
{
    public static SaveMenu Instance { get; private set; }

    private static readonly float[] OptionX = { 30f, 140f };
    private const float OptionY = 56f;

    private RectTransform root;
    private UIPanelAnim rootAnim;
    private TextMeshProUGUI header, location;
    private MenuList options;

    private string scene, spawnId, locationName;
    private Action onClosed;
    private bool saved;
    private int openedFrame;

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

    public void Open(string currentLocation, string sceneName, string respawnSpawnId, Action closed = null)
    {
        if (IsOpen) return;
        locationName = currentLocation;
        scene = sceneName;
        spawnId = respawnSpawnId;
        onClosed = closed;
        options.Reset();
        saved = false;
        IsOpen = true;
        openedFrame = Time.frameCount;
        GameInput.Lock(this);
        rootAnim.Show();
        Render();
    }

    private void Update()
    {
        if (!IsOpen || Time.frameCount == openedFrame) return;

        bool confirm = GameInput.InteractPressed;
        bool back = GameInput.CancelPressed;

        if (saved)
        {
            if (confirm || back) Close();
            return;
        }

        bool moved = options.Navigate();

        if (back || (confirm && options.Index == 1))
        {
            Close();
            return;
        }
        if (confirm && options.Index == 0)
        {
            saved = SaveSystem.Save(scene, spawnId, locationName);
            if (saved) AudioManager.Play(Sfx.Save);
            else
            {
                options.SetText(0, "Lỗi khi lưu!");
                return;
            }
        }
        if (saved || moved) Render(); // only when something changed

    }

    private void Close()
    {
        IsOpen = false;
        rootAnim.Hide();
        GameInput.Unlock(this);
        var callback = onClosed;
        onClosed = null;
        callback?.Invoke();
    }

    private void Render()
    {
        var p = GameState.Player;
        var color = saved ? UIFactory.Yellow : Color.white;
        header.text = $"{p.name}<pos=45%>LV {p.level}<pos=75%>{GameState.FormatPlayTime(GameState.PlayTime)}";
        header.color = color;
        location.text = locationName;
        location.color = color;

        options.SetText(0, saved ? "Đã lưu." : "Lưu");
        options.Count = saved ? 1 : OptionX.Length;
        options.Render(!saved);
        options.Labels[0].color = color;
    }

    private void Build()
    {
        var canvas = UIFactory.CreateCanvas("SaveMenuCanvas", transform, 95);
        root = UIFactory.CreateCentered("SaveMenu", canvas, new Vector2(240f, 84f));
        rootAnim = UIPanelAnim.Add(root, UIPanelAnim.Style.Pop);
        var box = UIFactory.CreateBox("Box", root, Vector2.zero, new Vector2(240f, 84f));

        header = UIFactory.CreateText("Header", box, new Vector2(12f, 8f), new Vector2(210f, 14f), UIFactory.SmallText, Color.white);
        location = UIFactory.CreateText("Location", box, new Vector2(12f, 28f), new Vector2(210f, 14f), UIFactory.SmallText, Color.white);
        UIFactory.FitOneLine(location); // long place names ("Tàn tích - Đại Sảnh Ba Phong Ấn")
        var positions = new Vector2[OptionX.Length];
        for (int i = 0; i < OptionX.Length; i++) positions[i] = new Vector2(OptionX[i], OptionY);
        options = new MenuList(box, positions, 90f, OptionX.Length, new[] { "Lưu", "Quay lại" });
    }
}
