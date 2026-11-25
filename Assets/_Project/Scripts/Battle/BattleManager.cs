using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Runs one battle, turn by turn:
///   Intro → PlayerMenu → (Fight | Act | Item | Mercy) → EnemyTurn (defense) → … → Victory / GameOver.
/// Supports 1 or 2 enemies. Builds the whole battle screen in code on Start, centered on the main
/// camera. Reads the encounter from <see cref="BattleContext"/>; when the Battle scene is played
/// directly in the Editor it uses <see cref="debugEncounter"/> instead.
/// </summary>
public class BattleManager : MonoBehaviour
{
    public enum State
    {
        Intro,
        PlayerMenu,
        SelectEnemy,
        Fight,
        Act,
        Item,
        Mercy,
        EnemyTurn,
        Victory,
        GameOver,
    }

    private const int ButtonFight = 0, ButtonAct = 1, ButtonItem = 2, ButtonMercy = 3;
    private static readonly Vector2 BoardCenter = new Vector2(0f, -28f);
    private static readonly Vector2 TextBoardSize = new Vector2(290f, 70f);
    private static readonly Vector2 MaxBoardSize = new Vector2(290f, 96f);
    private const float EnemyBaseY = 20f;

    [Tooltip("Used only when the Battle scene is played directly (no encounter from the overworld).")]
    [SerializeField] private Encounter debugEncounter = new Encounter();

    private BulletBoard board;
    private SoulController soul;
    private AttackRunner runner;
    private FightMinigame fight;
    private BattleUI ui;
    private Shaker shaker;
    private readonly List<BattleEnemy> enemies = new List<BattleEnemy>();
    private Encounter encounter;
    private int menuIndex;
    private int expGained, goldGained;

    public State Current { get; private set; }

    private static PlayerStats Player => GameState.Player;
    private IEnumerable<BattleEnemy> Active => enemies.Where(e => e.IsActive);

    private void Start()
    {
        encounter = BattleContext.Current ?? debugEncounter;
        if (encounter == null || encounter.enemies.Count(e => e != null) == 0)
        {
            Debug.LogError("[BattleManager] Không có kẻ địch: vào battle từ EncounterTrigger hoặc điền Debug Encounter.", this);
            return;
        }

        var cam = Camera.main;
        if (cam != null) transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
        shaker = gameObject.AddComponent<Shaker>();

        Build();
        AudioManager.PlayMusic(encounter.enemies.Where(e => e != null).Max(e => e.battleMusic));
        StartCoroutine(BattleLoop());
    }

    // ================================================================== Setup

    private void Build()
    {
        board = Child<BulletBoard>("BulletBoard");
        board.Build(BoardCenter, TextBoardSize);

        var list = encounter.enemies.Where(e => e != null).Take(2).ToList();
        for (int i = 0; i < list.Count; i++)
        {
            float x = list.Count == 1 ? 0f : (i == 0 ? -60f : 60f);
            var enemy = Child<BattleEnemy>($"Enemy_{list[i].name}");
            enemy.Build(list[i], new Vector2(x, EnemyBaseY));
            enemies.Add(enemy);
        }

        soul = Child<SoulController>("Soul");
        soul.Build(board);
        runner = Child<AttackRunner>("Bullets");
        runner.Build(board, soul);
        fight = Child<FightMinigame>("FightMinigame");
        fight.Build();
        ui = Child<BattleUI>("UI");
        ui.Build(new Rect(BoardCenter - TextBoardSize * 0.5f, TextBoardSize));
        ui.UpdateStatus(Player);
    }

    private T Child<T>(string childName) where T : Component
    {
        var go = new GameObject(childName);
        go.transform.SetParent(transform, false);
        return go.AddComponent<T>();
    }

    // ================================================================== Main loop

    private IEnumerator BattleLoop()
    {
        Current = State.Intro;
        yield return ui.ShowPages(enemies.Count == 1
            ? enemies[0].Data.encounterText
            : $"* {enemies[0].Data.displayName} và {enemies[1].Data.displayName} chặn đường!");

        while (true)
        {
            foreach (var e in enemies) e.GotMercyThisTurn = false;

            yield return PlayerTurn();
            ApplyConsecutiveRule();
            if (!Active.Any()) break;

            yield return EnemyTurn();
            if (Player.IsDead)
            {
                yield return GameOver();
                yield break;
            }
        }

        yield return Victory();
    }

    // ================================================================== Player turn

    private IEnumerator PlayerTurn()
    {
        string flavor = FlavorText();
        bool turnUsed = false;

        while (!turnUsed)
        {
            Current = State.PlayerMenu;
            ui.StartTyping(flavor);

            int button = -1;
            yield return ChooseButton(b => button = b);

            switch (button)
            {
                case ButtonFight:
                {
                    BattleEnemy target = null;
                    yield return SelectEnemy(t => target = t);
                    if (target == null) break;
                    yield return DoFight(target);
                    turnUsed = true;
                    break;
                }
                case ButtonAct:
                {
                    BattleEnemy target = null;
                    yield return SelectEnemy(t => target = t);
                    if (target == null) break;
                    int act = -1;
                    yield return SelectAct(target, a => act = a);
                    if (act < 0) break;
                    yield return DoAct(target, act);
                    turnUsed = true;
                    break;
                }
                case ButtonItem:
                {
                    Current = State.Item;
                    var bag = GameState.Inventory;
                    if (bag.Count == 0)
                    {
                        soul.Hide();
                        yield return ui.ShowPages("* Túi đồ của bạn trống rỗng.");
                        break;
                    }
                    int item = -1;
                    yield return Choose(bag.Items.Select(i => i.displayName).ToList(), null, c => item = c);
                    if (item < 0) break;
                    soul.Hide();
                    bool usable = bag.Items[item].type != ItemType.Key; // key items do nothing and cost no turn
                    var pages = bag.Use(item);
                    ui.UpdateStatus(Player);
                    yield return ui.ShowPages(pages);
                    turnUsed = usable;
                    break;
                }
                case ButtonMercy:
                {
                    Current = State.Mercy;
                    int choice = -1;
                    var color = Active.Any(e => e.CanSpare) ? UIFactory.Yellow : Color.white;
                    yield return Choose(new[] { "Tha" }, new[] { color }, c => choice = c);
                    if (choice < 0) break;
                    yield return DoSpare();
                    turnUsed = true;
                    break;
                }
            }
        }

        ui.SelectButton(-1);
        soul.Hide();
    }

    private IEnumerator ChooseButton(Action<int> result)
    {
        ui.SelectButton(menuIndex);
        soul.Show(ui.ButtonCursorPx(menuIndex));
        yield return null;

        while (true)
        {
            var nav = BattleInput.NavigatePressed;
            if (nav.x != 0)
            {
                menuIndex = (menuIndex + nav.x + BattleUI.ButtonLabels.Length) % BattleUI.ButtonLabels.Length;
                AudioManager.Play(Sfx.MenuMove);
                ui.SelectButton(menuIndex);
                soul.SetPosition(ui.ButtonCursorPx(menuIndex));
            }
            if (BattleInput.ConfirmPressed)
            {
                AudioManager.Play(Sfx.MenuSelect);
                result(menuIndex);
                yield return null;
                yield break;
            }
            if (ui.IsTyping && BattleInput.CancelPressed) ui.RevealAll();
            yield return null;
        }
    }

    /// <summary>Option list in the board (2 columns). Z picks, X cancels (-1).</summary>
    private IEnumerator Choose(IList<string> labels, IList<Color> colors, Action<int> result)
    {
        ui.ShowOptions(labels, colors);
        int index = 0;
        soul.Show(ui.OptionCursorPx(index));
        yield return null;

        while (true)
        {
            var nav = BattleInput.NavigatePressed;
            int next = index + nav.x - nav.y * 2;
            if (nav != Vector2Int.zero && next >= 0 && next < labels.Count)
            {
                index = next;
                AudioManager.Play(Sfx.MenuMove);
                soul.SetPosition(ui.OptionCursorPx(index));
            }
            if (BattleInput.ConfirmPressed)
            {
                AudioManager.Play(Sfx.MenuSelect);
                ui.HideOptions();
                result(index);
                yield return null;
                yield break;
            }
            if (BattleInput.CancelPressed)
            {
                ui.HideOptions();
                result(-1);
                yield return null;
                yield break;
            }
            yield return null;
        }
    }

    private IEnumerator SelectEnemy(Action<BattleEnemy> result)
    {
        Current = State.SelectEnemy;
        var targets = Active.ToList();
        int choice = -1;
        yield return Choose(
            targets.Select(e => e.Data.displayName).ToList(),
            targets.Select(e => e.CanSpare ? UIFactory.Yellow : Color.white).ToList(),
            c => choice = c);
        result(choice >= 0 ? targets[choice] : null);
    }

    /// <summary>Index 0 = "Kiểm tra" (Check), then the enemy's ACTs.</summary>
    private IEnumerator SelectAct(BattleEnemy target, Action<int> result)
    {
        Current = State.Act;
        var labels = new List<string> { "Kiểm tra" };
        labels.AddRange(target.Data.acts.Take(7).Select(a => a.actName));
        yield return Choose(labels, null, result);
    }

    private IEnumerator DoFight(BattleEnemy target)
    {
        Current = State.Fight;
        soul.Hide();
        ui.ClearText();

        float? multiplier = null;
        yield return fight.Play(board.Inner, m => multiplier = m);
        target.LastAct = null;

        var popupPos = target.TopPx + new Vector2(0f, 12f);
        if (multiplier == null)
        {
            yield return ui.DamagePopup(popupPos, "MISS", new Color(0.75f, 0.75f, 0.75f));
            yield break;
        }

        int raw = Player.Attack - target.Data.defense + UnityEngine.Random.Range(0, 3);
        int damage = Mathf.Max(1, Mathf.RoundToInt(raw * multiplier.Value));
        int oldHp = target.HP;
        bool died = target.TakeDamage(damage);
        AudioManager.Play(Sfx.EnemyHit);

        StartCoroutine(ui.DamagePopup(popupPos, damage.ToString(), Color.red));
        yield return target.HitRoutine(oldHp);

        if (died)
        {
            expGained += target.Data.expOnKill;
            goldGained += target.Data.goldOnKill;
            AudioManager.Play(Sfx.Dust);
            shaker.Shake(3f, 0.25f);
            yield return target.ExitRoutine();
            yield return OnEnemyKilled(target);
        }
    }

    private IEnumerator OnEnemyKilled(BattleEnemy killed)
    {
        foreach (var other in Active.ToList())
        {
            if (other == killed) continue;
            if (other.Data.fleesWhenAllyKilled)
            {
                other.MarkFled();
                AudioManager.Play(Sfx.Flee);
                yield return ui.ShowPages(other.Data.fleeText);
                yield return other.ExitRoutine();
            }
            else if (!other.Panicked && other.Data.panicAttacks.Any(a => a != null))
            {
                other.Panicked = true;
                other.AttackIndex = 0;
                yield return ui.ShowPages(other.Data.panicText);
            }
        }
    }

    private IEnumerator DoAct(BattleEnemy target, int actIndex)
    {
        Current = State.Act;
        soul.Hide();

        if (actIndex == 0)
        {
            var d = target.Data;
            yield return ui.ShowPages($"* {d.displayName.ToUpperInvariant()} - AT {d.attack} DF {d.defense}\n{d.checkText}");
            yield break;
        }

        var act = target.Data.acts[actIndex - 1];
        bool inOrder = (string.IsNullOrEmpty(act.requiresPreviousAct) || target.LastAct == act.requiresPreviousAct)
            && (!act.requiresAllyCalmed || enemies.All(o => o == target || !o.IsActive || o.CanSpare));
        target.LastAct = act.actName;

        List<string> pages;
        if (inOrder)
        {
            target.AddMercy(act.mercyGain);
            if (act.mercyGain > 0) target.GotMercyThisTurn = true;
            pages = act.lines.Count > 0 ? act.lines : new List<string> { $"* Bạn chọn {act.actName}." };
        }
        else
        {
            pages = act.wrongOrderLines.Count > 0 ? act.wrongOrderLines : new List<string> { "* Không có tác dụng gì..." };
        }
        yield return ui.ShowPages(pages);
    }

    private IEnumerator DoSpare()
    {
        soul.Hide();
        var spared = Active.Where(e => e.CanSpare).ToList();
        if (spared.Count == 0)
        {
            yield return ui.ShowPages("* Bạn ngỏ ý tha thứ...\n* Nhưng đối phương vẫn chưa muốn dừng lại.");
            yield break;
        }

        AudioManager.Play(Sfx.Spare);
        foreach (var e in spared)
        {
            e.MarkSpared();
            goldGained += e.Data.goldOnSpare;
            StartCoroutine(e.ExitRoutine());
        }
        yield return ui.ShowPages($"* Bạn đã tha cho {string.Join(" và ", spared.Select(e => e.Data.displayName))}.");
    }

    /// <summary>Enemies that need ACTs on consecutive turns lose their mercy when the chain breaks.</summary>
    private void ApplyConsecutiveRule()
    {
        foreach (var e in Active)
        {
            if (e.Data.requireConsecutiveActs && !e.GotMercyThisTurn && !e.CanSpare) e.ResetMercy();
        }
    }

    private string FlavorText()
    {
        var spareable = Active.FirstOrDefault(e => e.CanSpare);
        if (spareable != null) return spareable.Data.spareableText;

        var withText = Active.Where(e => e.Data.flavorTexts.Count > 0).ToList();
        if (withText.Count == 0) return Active.First().Data.encounterText;
        var texts = withText[UnityEngine.Random.Range(0, withText.Count)].Data.flavorTexts;
        return texts[UnityEngine.Random.Range(0, texts.Count)];
    }

    // ================================================================== Enemy turn

    private IEnumerator EnemyTurn()
    {
        Current = State.EnemyTurn;
        ui.ClearText();

        var patterns = new List<(AttackPattern pattern, int damage)>();
        BattleEnemy speaker = null;
        string introLine = null;
        foreach (var e in Active)
        {
            var attacks = (e.Panicked ? e.Data.panicAttacks : e.Data.attacks).Where(a => a != null).ToList();
            if (attacks.Count == 0) continue;
            var p = attacks[PatternIndex(e.AttackIndex, attacks.Count, e.Panicked ? 0 : e.Data.attackLoopStart)];
            e.AttackIndex++;
            patterns.Add((p, Mathf.Max(1, e.Data.attack - Player.Defense / 5)));
            if (introLine == null && !string.IsNullOrEmpty(p.introLine))
            {
                introLine = p.introLine;
                speaker = e;
            }
        }
        if (patterns.Count == 0) yield break;

        if (introLine != null)
        {
            ui.ShowBubble(speaker.TopPx, introLine);
            yield return null;
            for (float t = 0f; t < 3f && !BattleInput.ConfirmPressed; t += Time.deltaTime) yield return null;
            ui.HideBubble();
        }

        var size = Vector2.zero;
        foreach (var (p, _) in patterns) size = Vector2.Max(size, p.boardSize);
        size = Vector2.Min(size, MaxBoardSize);
        yield return board.ResizeTo(size);

        soul.Show(board.Inner.center);
        soul.Controllable = true;
        yield return runner.Run(patterns, OnBulletHit);
        soul.Hide();

        if (!Player.IsDead) yield return board.ResizeTo(TextBoardSize);
    }

    /// <summary>Turn n uses pattern n; past the end it cycles from <paramref name="loopStart"/> (multi-phase bosses).</summary>
    private static int PatternIndex(int turn, int count, int loopStart)
    {
        if (turn < count) return turn;
        loopStart = Mathf.Clamp(loopStart, 0, count - 1);
        return loopStart + (turn - count) % (count - loopStart);
    }

    private bool OnBulletHit(int damage)
    {
        if (encounter.tutorial)
        {
            if (Player.hp < 5) return false; // tutorial: bullets miss on low HP, the battle cannot be lost
            damage = 1;
        }

        Player.TakeDamage(damage);
        AudioManager.Play(Sfx.Hurt);
        ui.UpdateStatus(Player);
        shaker.Shake(2f, 0.18f);
        soul.Flash(0.12f);
        board.Flash(new Color(1f, 0.25f, 0.25f), 0.18f);
        if (Player.IsDead) runner.Stop();
        return true;
    }

    // ================================================================== End of battle

    private IEnumerator Victory()
    {
        Current = State.Victory;
        soul.Hide();
        AudioManager.StopMusic();

        int levels = Player.AddExp(expGained);
        Player.gold += goldGained;
        ui.UpdateStatus(Player);

        bool anyKilled = enemies.Any(e => e.State == EnemyState.Killed);
        GameState.SetOutcome(encounter.id, anyKilled ? EncounterOutcome.Killed : EncounterOutcome.Spared, encounter.countsTowardMemory);

        var pages = new List<string> { $"* BẠN THẮNG!\n* Nhận được {expGained} EXP và {goldGained} Vàng." };
        if (levels > 0)
        {
            pages.Add("* LV của bạn tăng lên!");
            AudioManager.Play(Sfx.LevelUp);
        }
        yield return ui.ShowPages(pages);

        if (BattleContext.ReturnScene != null) SceneLoader.Instance.ReturnFromBattle();
        else Debug.Log("[BattleManager] Trận đấu kết thúc (chế độ test, không có scene để quay về).");
    }

    private IEnumerator GameOver()
    {
        Current = State.GameOver;
        AudioManager.StopMusic(0f);
        board.gameObject.SetActive(false);
        foreach (var e in enemies) e.gameObject.SetActive(false);
        ui.SetHudVisible(false);
        ui.ClearText();

        // The heart, alone on screen, cracks, then bursts.
        soul.Show(soul.Position);
        yield return new WaitForSeconds(0.8f);
        soul.Crack();
        AudioManager.Play(Sfx.HeartBreak);
        yield return new WaitForSeconds(1f);
        AudioManager.Play(Sfx.HeartBreak);
        yield return soul.Shatter();
        yield return new WaitForSeconds(0.4f);

        AudioManager.PlayMusic(Music.GameOver);
        yield return ui.FadeInBigText("GAME OVER", Color.white, 1.5f);
        yield return new WaitForSeconds(0.5f);
        yield return ui.ShowPages("* Đừng bỏ cuộc...\n* Hãy giữ vững quyết tâm!");

        // X does not skip the choice: the player has to pick one.
        int choice = -1;
        while (choice < 0) yield return Choose(new[] { "Tiếp tục", "Về menu chính" }, null, c => choice = c);
        soul.Hide();

        string returnScene = BattleContext.ReturnScene;
        BattleContext.End();

        if (choice == 1)
        {
            SceneLoader.Instance.LoadScene(MainMenuScreen.SceneName);
            yield break;
        }

        // Back to the last campfire save: everything since then is lost.
        if (SaveSystem.TryLoad(out var save))
        {
            SceneLoader.Instance.LoadScene(save.scene, save.spawnId);
            yield break;
        }

        // No save yet: full HP, back to the start of the level the battle began in.
        Player.HealFull();
        string scene = GameState.RespawnScene ?? returnScene;
        string spawn = GameState.RespawnScene != null ? GameState.RespawnSpawnId : SpawnPoint.DefaultId;
        SceneLoader.Instance.LoadScene(scene ?? BattleContext.BattleSceneName, spawn);
    }
}
