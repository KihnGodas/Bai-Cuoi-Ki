using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// The C menu in the overworld: a summary box (name, LV, HP, Gold) and two entries:
///   TÚI ĐỒ → item list → DÙNG / THÔNG TIN / BỎ (the result is shown in the dialogue box)
///   CHỈ SỐ → LV, HP, AT, DF, EXP, next LV, equipment, Gold.
/// Labels are short on purpose: KVN-97 is monospace and wide (≈ 8 px per letter at size 9).
/// Z confirms, X goes back, C closes. Player input is locked while it is open.
/// </summary>
public class OverworldMenu : MonoBehaviour
{
    private enum Mode
    {
        Closed,
        Main,
        Items,
        ItemAction,
        Stats,
    }

    private static readonly string[] MainLabels = { "TÚI ĐỒ", "CHỈ SỐ" };
    private static readonly string[] ActionLabels = { "DÙNG", "THÔNG TIN", "BỎ" };
    private static readonly float[] ActionX = { 18f, 66f, 156f };
    private const float ActionY = 182f;

    private RectTransform root;
    private TextMeshProUGUI summary;
    private RectTransform rightBox;
    private MenuList mainList, itemList, actionList;
    private TextMeshProUGUI statsText;
    // Left column slides in from the left, the item / stats box from the right.
    private UIPanelAnim summaryAnim, mainAnim, rightAnim;

    private Mode mode = Mode.Closed;

    public bool IsOpen => mode != Mode.Closed;

    private static Inventory Bag => GameState.Inventory;

    private void Awake()
    {
        Build();
        summaryAnim.HideInstant();
        mainAnim.HideInstant();
        rightAnim.HideInstant();
    }

    private void Update()
    {
        if (mode == Mode.Closed)
        {
            if (GameInput.MenuPressed && !GameInput.IsBlocked && CanOpen()) Open();
            return;
        }

        bool confirm = GameInput.InteractPressed;
        bool back = GameInput.CancelPressed;

        if (GameInput.MenuPressed)
        {
            Close();
            return;
        }

        // Re-render only when something changed: rebuilding TMP text every frame is costly.
        var before = mode;
        bool moved = false;

        switch (mode)
        {
            case Mode.Main:
                moved = mainList.Navigate();
                if (back) { Close(); return; }
                if (confirm && mainList.CurrentEnabled)
                {
                    mode = mainList.Index == 0 ? Mode.Items : Mode.Stats;
                    itemList.Reset();
                }
                break;

            case Mode.Items:
                moved = itemList.Navigate();
                if (back) mode = Mode.Main;
                else if (confirm) { mode = Mode.ItemAction; actionList.Reset(); }
                break;

            case Mode.ItemAction:
                moved = actionList.Navigate();
                if (back) mode = Mode.Items;
                else if (confirm) { DoItemAction(); return; }
                break;

            case Mode.Stats:
                if (back || confirm) mode = Mode.Main;
                break;
        }
        if (mode != before)
        {
            // Deeper in the menu = select, back = move.
            AudioManager.Play(mode > before ? Sfx.MenuSelect : Sfx.MenuMove);
        }
        else if (!moved) return;
        Render();
    }

    private static bool CanOpen() =>
        FindFirstObjectByType<PlayerController>() != null && SceneLoader.Instance != null && !SceneLoader.Instance.IsBusy;

    private void Open()
    {
        AudioManager.Play(Sfx.MenuMove);
        GameInput.Lock(this);
        mode = Mode.Main;
        mainList.Reset();
        summaryAnim.Show();
        mainAnim.Show(0.04f);
        Render();
    }

    private void Close()
    {
        mode = Mode.Closed;
        summaryAnim.Hide();
        mainAnim.Hide();
        rightAnim.Hide();
        GameInput.Unlock(this);
    }

    private void DoItemAction()
    {
        List<string> pages;
        switch (actionList.Index)
        {
            case 0: pages = Bag.Use(itemList.Index); break;
            case 1: pages = Bag.Info(itemList.Index); break;
            default: pages = Bag.Drop(itemList.Index); break;
        }
        AudioManager.Play(Sfx.MenuSelect);
        Close();
        DialogueRunner.Instance.Play(pages);
    }

    // ---------------------------------------------------------------- View

    private void Render()
    {
        var p = GameState.Player;
        summary.text = $"{p.name}\nLV {p.level}\nHP {p.hp}/{p.MaxHP}\nG  {p.gold}";
        mainList.Render(mode == Mode.Main);

        bool showItems = mode == Mode.Items || mode == Mode.ItemAction;
        if (!showItems && mode != Mode.Stats)
        {
            // Slides out with its last content still drawn.
            rightAnim.Hide();
            return;
        }
        if (!rightAnim.IsShowing) rightAnim.Show();
        statsText.gameObject.SetActive(mode == Mode.Stats);

        itemList.Count = Bag.Count;
        for (int i = 0; i < Bag.Count; i++) itemList.SetText(i, Bag.Items[i].displayName);
        if (showItems)
        {
            itemList.Render(mode == Mode.Items);
            actionList.Render(mode == Mode.ItemAction);
        }
        else
        {
            itemList.SetVisible(false);
            actionList.SetVisible(false);
        }

        if (mode == Mode.Stats) statsText.text = StatsText(p);
    }

    private static string StatsText(PlayerStats p)
    {
        var bag = GameState.Inventory;
        int baseAt = p.Attack - p.weaponAttack;
        int baseDf = p.Defense - p.armorDefense;
        string weapon = bag.Weapon != null ? bag.Weapon.displayName : "(không có)";
        string armor = bag.Armor != null ? bag.Armor.displayName : "(không có)";
        // Two short columns (<pos>) so no line is wider than the box.
        return $"\"{p.name}\"\n\n" +
               $"LV {p.level}\n" +
               $"HP {p.hp} / {p.MaxHP}\n\n" +
               $"AT {baseAt} ({p.weaponAttack})<pos=55%>EXP {p.exp}\n" +
               $"DF {baseDf} ({p.armorDefense})<pos=55%>TIẾP {p.ExpToNext}\n\n" +
               $"VŨ KHÍ: {weapon}\n" +
               $"GIÁP: {armor}\n\n" +
               $"VÀNG: {p.gold}";
    }

    private void Build()
    {
        root = UIFactory.CreateCanvas("OverworldMenuCanvas", transform, 90);

        var summaryBox = UIFactory.CreateBox("Summary", root, new Vector2(16f, 16f), new Vector2(78f, 56f));
        summary = UIFactory.CreateText("SummaryText", summaryBox, new Vector2(6f, 3f), new Vector2(66f, 48f), UIFactory.SmallText, Color.white);

        var mainBox = UIFactory.CreateBox("Main", root, new Vector2(16f, 78f), new Vector2(78f, 40f));
        mainList = new MenuList(mainBox, MenuList.Layout(new Vector2(18f, 5f), new Vector2(0f, 14f), MainLabels.Length), 56f, 1, MainLabels)
        {
            IsEnabled = i => i != 0 || Bag.Count > 0,
        };

        rightBox = UIFactory.CreateBox("Right", root, new Vector2(100f, 16f), new Vector2(204f, 208f));
        itemList = new MenuList(rightBox, MenuList.Layout(new Vector2(20f, 6f), new Vector2(0f, 18f), Inventory.Capacity), 176f);
        var actionPositions = new Vector2[ActionLabels.Length];
        for (int i = 0; i < ActionLabels.Length; i++) actionPositions[i] = new Vector2(ActionX[i], ActionY);
        actionList = new MenuList(rightBox, actionPositions, 80f, ActionLabels.Length, ActionLabels);
        statsText = UIFactory.CreateText("Stats", rightBox, new Vector2(12f, 8f), new Vector2(180f, 190f), UIFactory.SmallText, Color.white);

        // CreateBox returns the fill; its parent (the white border) is the whole box.
        summaryAnim = UIPanelAnim.Add((RectTransform)summaryBox.parent, UIPanelAnim.Style.FromLeft, 0.14f, 20f);
        mainAnim = UIPanelAnim.Add((RectTransform)mainBox.parent, UIPanelAnim.Style.FromLeft, 0.14f, 20f);
        rightAnim = UIPanelAnim.Add((RectTransform)rightBox.parent, UIPanelAnim.Style.FromRight, 0.16f, 28f);
    }
}
