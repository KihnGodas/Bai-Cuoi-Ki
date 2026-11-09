using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// A list of text options with the red heart cursor, laid out in a grid (1 column = vertical list,
/// N columns = one row). Handles arrow-key navigation, its sound and the gray "disabled" color;
/// the owner reads Z / X itself. Entries past <see cref="Count"/> are hidden (item lists).
/// </summary>
public class MenuList
{
    private readonly List<TextMeshProUGUI> labels = new List<TextMeshProUGUI>();
    private readonly List<Vector2> positions = new List<Vector2>();
    private readonly RectTransform heart;
    private readonly CursorGlide glide;
    private readonly int columns;
    private int count;
    private bool snapCursor = true;

    /// <summary>Entries that can be pointed at but not picked (drawn gray).</summary>
    public Func<int, bool> IsEnabled;

    public int Index { get; set; }
    public IReadOnlyList<TextMeshProUGUI> Labels => labels;
    public RectTransform Cursor => heart;
    public bool CurrentEnabled => IsEnabled == null || IsEnabled(Index);

    public int Count
    {
        get => count;
        set
        {
            count = Mathf.Clamp(value, 0, labels.Count);
            Index = Mathf.Clamp(Index, 0, Mathf.Max(0, count - 1));
        }
    }

    /// <param name="topLefts">Top-left of each label (reference px in <paramref name="parent"/>).</param>
    public MenuList(RectTransform parent, IList<Vector2> topLefts, float labelWidth, int columns = 1, IList<string> texts = null)
    {
        this.columns = Mathf.Max(1, columns);
        for (int i = 0; i < topLefts.Count; i++)
        {
            var t = UIFactory.CreateText($"Option{i}", parent, topLefts[i], new Vector2(labelWidth, 14f), UIFactory.SmallText, Color.white);
            UIFactory.FitOneLine(t);
            if (texts != null && i < texts.Count) t.text = texts[i];
            labels.Add(t);
            positions.Add(topLefts[i]);
        }
        count = labels.Count;
        heart = UIFactory.CreateHeart(parent);
        glide = heart.gameObject.AddComponent<CursorGlide>();
    }

    /// <summary>Selects <paramref name="index"/> and makes the next <see cref="Render"/> put the heart there without gliding (menu just opened).</summary>
    public void Reset(int index = 0)
    {
        Index = index;
        snapCursor = true;
    }

    /// <summary>Evenly spaced top-left positions: <paramref name="n"/> entries from <paramref name="start"/>.</summary>
    public static Vector2[] Layout(Vector2 start, Vector2 step, int n)
    {
        var p = new Vector2[n];
        for (int i = 0; i < n; i++) p[i] = start + step * i;
        return p;
    }

    /// <summary>Moves the cursor from this frame's arrow input. True (and a sound) if it moved.</summary>
    public bool Navigate()
    {
        if (count == 0) return false;
        var nav = GameInput.NavigatePressed;
        if (nav == Vector2Int.zero) return false;

        int next = Index + nav.x - nav.y * columns;
        // In a single row up / down does nothing; in a single column left / right does nothing.
        if (columns == 1 && nav.x != 0) return false;
        if (columns >= count && nav.y != 0) return false;
        if (next < 0 || next >= count) return false;

        Index = next;
        AudioManager.Play(Sfx.MenuMove);
        return true;
    }

    /// <summary>Shows the first <see cref="Count"/> labels (gray when disabled) and places the heart.</summary>
    public void Render(bool showCursor = true)
    {
        for (int i = 0; i < labels.Count; i++)
        {
            bool used = i < count;
            labels[i].gameObject.SetActive(used);
            if (used) labels[i].color = IsEnabled == null || IsEnabled(i) ? Color.white : UIFactory.Gray;
        }
        // A heart that was not on screen appears at its spot; a visible one glides there.
        bool wasVisible = heart.gameObject.activeInHierarchy;
        heart.gameObject.SetActive(showCursor && count > 0);
        if (count == 0) return;
        var p = positions[Index] + UIFactory.CursorOffset;
        glide.MoveTo(new Vector2(p.x, -p.y), snapCursor || !wasVisible);
        snapCursor = false;
    }

    public void SetVisible(bool visible)
    {
        foreach (var t in labels) t.gameObject.SetActive(visible);
        heart.gameObject.SetActive(visible);
    }

    public void SetText(int i, string text) => labels[i].text = text;
}
