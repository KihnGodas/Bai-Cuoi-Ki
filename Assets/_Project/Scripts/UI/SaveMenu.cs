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
    private TextMeshProUGUI header, location;
    private TextMeshProUGUI[] options;
    private RectTransform heart;

    private string scene, spawnId, locationName;
    private Action onClosed;
    private int index;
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
        root.gameObject.SetActive(false);
    }

    public void Open(string currentLocation, string sceneName, string respawnSpawnId, Action closed = null)
    {
        if (IsOpen) return;
        locationName = currentLocation;
        scene = sceneName;
        spawnId = respawnSpawnId;
        onClosed = closed;
        index = 0;
        saved = false;
        IsOpen = true;
        openedFrame = Time.frameCount;
        GameInput.Lock(this);
        root.gameObject.SetActive(true);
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

        var nav = GameInput.NavigatePressed;
        int before = index;
        if (nav.x != 0) index = Mathf.Clamp(index + nav.x, 0, OptionX.Length - 1);

        if (back || (confirm && index == 1))
        {
            Close();
            return;
        }
        if (confirm && index == 0)
        {
            saved = SaveSystem.Save(scene, spawnId, locationName);
            if (saved) AudioManager.Play(Sfx.Save);
            else
            {
                options[0].text = "Lỗi khi lưu!";
                return;
            }
        }
        if (index != before) AudioManager.Play(Sfx.MenuMove);
        if (saved || index != before) Render(); // only when something changed

    }

    private void Close()
    {
        IsOpen = false;
        root.gameObject.SetActive(false);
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

        options[0].text = saved ? "Đã lưu." : "Lưu";
        options[0].color = color;
        options[1].gameObject.SetActive(!saved);
        heart.gameObject.SetActive(!saved);
        UIFactory.MoveTo(heart, new Vector2(OptionX[index] - 13f, OptionY + 3f));
    }

    private void Build()
    {
        var canvas = UIFactory.CreateCanvas("SaveMenuCanvas", transform, 95);
        root = UIFactory.CreateCentered("SaveMenu", canvas, new Vector2(240f, 84f));
        var box = UIFactory.CreateBox("Box", root, Vector2.zero, new Vector2(240f, 84f));

        header = UIFactory.CreateText("Header", box, new Vector2(12f, 8f), new Vector2(210f, 14f), UIFactory.SmallText, Color.white);
        location = UIFactory.CreateText("Location", box, new Vector2(12f, 28f), new Vector2(210f, 14f), UIFactory.SmallText, Color.white);
        UIFactory.FitOneLine(location); // long place names ("Tàn tích - Đại Sảnh Ba Phong Ấn")
        options = new TextMeshProUGUI[OptionX.Length];
        for (int i = 0; i < OptionX.Length; i++)
        {
            options[i] = UIFactory.CreateText($"Option{i}", box, new Vector2(OptionX[i], OptionY), new Vector2(90f, 14f), UIFactory.SmallText, Color.white);
        }
        options[1].text = "Quay lại";
        heart = UIFactory.CreateHeart(box);
    }
}
