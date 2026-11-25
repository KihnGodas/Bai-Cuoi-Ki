using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One enemy type: stats, rewards, ACT options and the bullet patterns it uses on its turn.
/// Text supports TextMeshPro rich text.
/// </summary>
[CreateAssetMenu(fileName = "ENM_New", menuName = "Final Gem/Enemy")]
public class EnemyData : ScriptableObject
{
    [Serializable]
    public class ActOption
    {
        public string actName = "Nói chuyện";
        [Tooltip("Pages shown after choosing this ACT.")]
        [TextArea(2, 4)] public List<string> lines = new List<string>();
        [Tooltip("Mercy added (mercy is spareable at Mercy To Spare).")]
        public int mercyGain = 100;
        [Tooltip("Optional: this ACT only works right after the ACT with this name (e.g. 'Khen ngợi' → 'Khích lệ').")]
        public string requiresPreviousAct;
        [Tooltip("Optional (2-enemy battles): only works once every other enemy is spared or can be spared (e.g. Golem: 'Nhường đường' after the bat).")]
        public bool requiresAllyCalmed;
        [Tooltip("Pages shown instead when the required previous ACT (or calmed ally) is missing.")]
        [TextArea(2, 4)] public List<string> wrongOrderLines = new List<string>();
    }

    [Header("Info")]
    public string displayName = "Kẻ địch";
    [Tooltip("Placeholder box is drawn when empty.")]
    public Sprite sprite;
    public Color placeholderColor = Color.white;
    [Tooltip("Optional idle loop drawn over Sprite in battle (same size, frame 0 = Sprite).")]
    public Sprite[] idleFrames = new Sprite[0];
    public float idleFps = 6f;
    [Tooltip("Battle bob height in screen pixels (0 = stays on the ground).")]
    public float idleBobPx;
    public float idleBobPeriod = 1.6f;
    [TextArea(2, 4)] public string checkText = "* Một kẻ địch bí ẩn.";
    [Tooltip("Text when the battle starts.")]
    [TextArea(1, 3)] public string encounterText = "* Một kẻ địch xuất hiện!";
    [Tooltip("Random status text at the start of each player turn.")]
    [TextArea(1, 3)] public List<string> flavorTexts = new List<string>();
    [Tooltip("Status text once the enemy can be spared.")]
    [TextArea(1, 3)] public string spareableText = "* Kẻ địch không còn muốn đánh nữa.";
    [Tooltip("Battle music. With 2 enemies the bigger one wins (Boss > MiniBoss > Battle).")]
    public Music battleMusic = Music.Battle;

    [Header("Stats")]
    public int maxHP = 20;
    [Tooltip("Bullet damage = max(1, Attack − ⌊player DF / 5⌋).")]
    public int attack = 4;
    public int defense;

    [Header("Rewards")]
    public int expOnKill = 5;
    public int goldOnKill = 5;
    public int goldOnSpare = 5;

    [Header("Mercy")]
    public int mercyToSpare = 100;
    [Tooltip("Mercy resets to 0 when the player does anything other than a mercy-giving ACT (e.g. Hiệp Sĩ Mù: 3 turns in a row).")]
    public bool requireConsecutiveActs;
    public List<ActOption> acts = new List<ActOption>();

    [Header("Two-enemy battles")]
    [Tooltip("If another enemy in the battle is killed, this one runs away.")]
    public bool fleesWhenAllyKilled;
    [TextArea(1, 3)] public string fleeText = "* Kẻ địch hoảng sợ bỏ chạy!";
    [Tooltip("If another enemy is killed (and this one does not flee), it panics and uses these patterns instead.")]
    public List<AttackPattern> panicAttacks = new List<AttackPattern>();
    [TextArea(1, 3)] public string panicText = "* Kẻ địch hoảng loạn!";

    [Header("Defense phase")]
    [Tooltip("One pattern per enemy turn, cycling. With 2 enemies both patterns run at once.")]
    public List<AttackPattern> attacks = new List<AttackPattern>();
    [Tooltip("After the last pattern, cycle again from this index (boss: 3 = stay in phase 2 instead of going back to turn 1).")]
    public int attackLoopStart;
}
