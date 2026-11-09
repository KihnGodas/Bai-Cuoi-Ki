using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Small "Có / Không" question box drawn on top of a menu. The owner calls <see cref="Tick"/> from
/// its Update while <see cref="IsOpen"/>. Starts on "Không" so a double Z press never confirms
/// by accident; X answers no.
/// </summary>
public class ConfirmBox
{
    private readonly UIPanelAnim anim;
    private readonly TextMeshProUGUI message;
    private readonly MenuList options;
    private Action<bool> onAnswer;
    private int openedFrame;

    public bool IsOpen { get; private set; }

    public ConfirmBox(RectTransform canvas)
    {
        var root = UIFactory.CreateCentered("Confirm", canvas, new Vector2(240f, 72f));
        var box = UIFactory.CreateBox("Box", root, Vector2.zero, new Vector2(240f, 72f));
        message = UIFactory.CreateText("Message", box, new Vector2(10f, 6f), new Vector2(214f, 36f), UIFactory.SmallText, Color.white);
        options = new MenuList(box, new[] { new Vector2(70f, 46f), new Vector2(140f, 46f) }, 60f, 2, new[] { "Có", "Không" });
        anim = UIPanelAnim.Add(root, UIPanelAnim.Style.Pop, 0.12f);
        anim.HideInstant();
    }

    public void Open(string text, Action<bool> answer)
    {
        message.text = text;
        onAnswer = answer;
        IsOpen = true;
        openedFrame = Time.frameCount;
        anim.Show();
        options.Reset(1);
        options.Render();
    }

    public void Tick()
    {
        if (!IsOpen || Time.frameCount == openedFrame) return;

        if (options.Navigate()) options.Render();
        if (GameInput.CancelPressed) Answer(false);
        else if (GameInput.InteractPressed) Answer(options.Index == 0);
    }

    private void Answer(bool yes)
    {
        AudioManager.Play(yes ? Sfx.MenuSelect : Sfx.MenuMove);
        IsOpen = false;
        anim.Hide();
        var callback = onAnswer;
        onAnswer = null;
        callback?.Invoke(yes);
    }
}
