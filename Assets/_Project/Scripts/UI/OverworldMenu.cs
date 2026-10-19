using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// The C menu in the overworld: a summary box (name, LV, HP, Gold) and two entries:
///   VẬT PHẨM  → item list → DÙNG / THÔNG TIN / BỎ (the result is shown in the dialogue box)
///   TRẠNG THÁI → LV, HP, AT, DF, EXP, next LV, equipment, Gold.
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

    private static readonly string[] MainLabels = { "VẬT PHẨM", "TRẠNG THÁI" };
    private static readonly string[] ActionLabels = { "DÙNG", "THÔNG TIN", "BỎ" };
    private static readonly float[] ActionX = { 18f, 70f, 150f };
    private const float ActionY = 182f;

    private RectTransform root;
    private TextMeshProUGUI summary;
    private readonly List<TextMeshProUGUI> mainOptions = new List<TextMeshProUGUI>();
    private RectTransform mainHeart;
    private RectTransform rightBox;
    private RectTransform rightHeart;
    private readonly List<TextMeshProUGUI> itemRows = new List<TextMeshProUGUI>();
    private readonly List<TextMeshProUGUI> actionTexts = new List<TextMeshProUGUI>();
    private TextMeshProUGUI statsText;

    private Mode mode = Mode.Closed;
    private int mainIndex, itemIndex, actionIndex;

    public bool IsOpen => mode != Mode.Closed;

    private static Inventory Bag => GameState.Inventory;

    private void Awake()
    {
        Build();
        root.gameObject.SetActive(false);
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
        var nav = GameInput.NavigatePressed;

        if (GameInput.MenuPressed)
        {
            Close();
            return;
        }

        switch (mode)
        {
            case Mode.Main:
                if (nav.y != 0) mainIndex = Mathf.Clamp(mainIndex - nav.y, 0, MainLabels.Length - 1);
                if (back) { Close(); return; }
                if (confirm)
                {
                    if (mainIndex == 0 && Bag.Count > 0) { mode = Mode.Items; itemIndex = 0; }
                    else if (mainIndex == 1) mode = Mode.Stats;
                }
                break;

            case Mode.Items:
                if (nav.y != 0) itemIndex = Mathf.Clamp(itemIndex - nav.y, 0, Bag.Count - 1);
                if (back) mode = Mode.Main;
                else if (confirm) { mode = Mode.ItemAction; actionIndex = 0; }
                break;

            case Mode.ItemAction:
                if (nav.x != 0) actionIndex = Mathf.Clamp(actionIndex + nav.x, 0, ActionLabels.Length - 1);
                if (back) mode = Mode.Items;
                else if (confirm) { DoItemAction(); return; }
                break;

            case Mode.Stats:
                if (back || confirm) mode = Mode.Main;
                break;
        }
        Render();
    }

    private static bool CanOpen() =>
        FindFirstObjectByType<PlayerController>() != null && SceneLoader.Instance != null && !SceneLoader.Instance.IsBusy;

    private void Open()
    {
        GameInput.Lock(this);
        mode = Mode.Main;
        mainIndex = 0;
        root.gameObject.SetActive(true);
        Render();
    }

    private void Close()
    {
        mode = Mode.Closed;
        root.gameObject.SetActive(false);
        GameInput.Unlock(this);
    }

    private void DoItemAction()
    {
        List<string> pages;
        switch (actionIndex)
        {
            case 0: pages = Bag.Use(itemIndex); break;
            case 1: pages = Bag.Info(itemIndex); break;
            default: pages = Bag.Drop(itemIndex); break;
        }
        Close();
        DialogueRunner.Instance.Play(pages);
    }

    // ---------------------------------------------------------------- View

    private void Render()
    {
        var p = GameState.Player;
        summary.text = $"{p.name}\n<size=8>LV  {p.level}\nHP  {p.hp}/{p.MaxHP}\nG   {p.gold}</size>";

        for (int i = 0; i < mainOptions.Count; i++)
        {
            mainOptions[i].color = i == 0 && Bag.Count == 0 ? UIFactory.Gray : Color.white;
        }
        mainHeart.gameObject.SetActive(mode == Mode.Main);
        UIFactory.MoveTo(mainHeart, new Vector2(5f, 8f + mainIndex * 14f));

        bool showItems = mode == Mode.Items || mode == Mode.ItemAction;
        rightBox.parent.gameObject.SetActive(showItems || mode == Mode.Stats);
        statsText.gameObject.SetActive(mode == Mode.Stats);
        for (int i = 0; i < itemRows.Count; i++)
        {
            bool used = showItems && i < Bag.Count;
            itemRows[i].gameObject.SetActive(used);
            if (used) itemRows[i].text = Bag.Items[i].displayName;
        }
        foreach (var t in actionTexts) t.gameObject.SetActive(showItems);

        rightHeart.gameObject.SetActive(showItems);
        if (mode == Mode.Items) UIFactory.MoveTo(rightHeart, new Vector2(6f, 9f + itemIndex * 18f));
        if (mode == Mode.ItemAction) UIFactory.MoveTo(rightHeart, new Vector2(ActionX[actionIndex] - 12f, ActionY + 3f));

        if (mode == Mode.Stats) statsText.text = StatsText(p);
    }

    private static string StatsText(PlayerStats p)
    {
        var bag = GameState.Inventory;
        int baseAt = p.Attack - p.weaponAttack;
        int baseDf = p.Defense - p.armorDefense;
        string weapon = bag.Weapon != null ? bag.Weapon.displayName : "(không có)";
        string armor = bag.Armor != null ? bag.Armor.displayName : "(không có)";
        return $"\"{p.name}\"\n\n" +
               $"LV  {p.level}\n" +
               $"HP  {p.hp} / {p.MaxHP}\n\n" +
               $"AT  {baseAt} ({p.weaponAttack})        EXP: {p.exp}\n" +
               $"DF  {baseDf} ({p.armorDefense})        TIẾP: {p.ExpToNext}\n\n" +
               $"VŨ KHÍ: {weapon}\n" +
               $"GIÁP: {armor}\n\n" +
               $"VÀNG: {p.gold}";
    }

    private void Build()
    {
        root = UIFactory.CreateCanvas("OverworldMenuCanvas", transform, 90);

        var summaryBox = UIFactory.CreateBox("Summary", root, new Vector2(16f, 16f), new Vector2(78f, 56f));
        summary = UIFactory.CreateText("SummaryText", summaryBox, new Vector2(6f, 3f), new Vector2(66f, 48f), 10, Color.white);

        var mainBox = UIFactory.CreateBox("Main", root, new Vector2(16f, 78f), new Vector2(78f, 40f));
        for (int i = 0; i < MainLabels.Length; i++)
        {
            var t = UIFactory.CreateText($"Main{i}", mainBox, new Vector2(18f, 5f + i * 14f), new Vector2(56f, 14f), 9, Color.white);
            t.text = MainLabels[i];
            mainOptions.Add(t);
        }
        mainHeart = UIFactory.CreateHeart(mainBox);

        rightBox = UIFactory.CreateBox("Right", root, new Vector2(100f, 16f), new Vector2(204f, 208f));
        for (int i = 0; i < Inventory.Capacity; i++)
        {
            itemRows.Add(UIFactory.CreateText($"Item{i}", rightBox, new Vector2(20f, 6f + i * 18f), new Vector2(170f, 16f), 10, Color.white));
        }
        for (int i = 0; i < ActionLabels.Length; i++)
        {
            var t = UIFactory.CreateText($"Action{i}", rightBox, new Vector2(ActionX[i], ActionY), new Vector2(70f, 14f), 10, Color.white);
            t.text = ActionLabels[i];
            actionTexts.Add(t);
        }
        statsText = UIFactory.CreateText("Stats", rightBox, new Vector2(12f, 8f), new Vector2(178f, 190f), 10, Color.white);
        rightHeart = UIFactory.CreateHeart(rightBox);
    }
}
