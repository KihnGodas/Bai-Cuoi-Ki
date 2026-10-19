using System;
using System.Collections.Generic;
using UnityEngine;

public enum BulletColor
{
    /// <summary>Always hurts: dodge it.</summary>
    White,
    /// <summary>Hurts only while the soul is moving: stand still.</summary>
    Blue,
}

public enum WaveShape
{
    /// <summary>Falls straight down from a random x at the top.</summary>
    Rain,
    /// <summary>Flies horizontally from the side while waving up and down.</summary>
    Sine,
    /// <summary>Flies straight across from the side at a random height.</summary>
    Horizontal,
    /// <summary>A ring of bullets around the soul that spins and closes in.</summary>
    ShrinkingRing,
    /// <summary>A full-height column with a gap, sweeping left ↔ right.</summary>
    SweepHorizontal,
    /// <summary>A full-width row with a gap, sweeping top ↔ bottom.</summary>
    SweepVertical,
}

/// <summary>
/// The defense phase of one enemy turn: bullet board size, duration and a list of waves.
/// All distances are in screen pixels of the 320×240 view (20 px = 1 tile).
/// </summary>
[CreateAssetMenu(fileName = "ATK_New", menuName = "Final Gem/Attack Pattern")]
public class AttackPattern : ScriptableObject
{
    [Serializable]
    public class Wave
    {
        public WaveShape shape = WaveShape.Rain;
        public BulletColor color = BulletColor.White;
        [Tooltip("Seconds after the turn starts.")]
        public float startTime;
        [Tooltip("Number of spawns (bullets, rings or sweeps).")]
        public int count = 5;
        [Tooltip("Seconds between spawns.")]
        public float interval = 0.4f;
        [Tooltip("Pixels per second.")]
        public float speed = 60f;
        [Tooltip("Bullet radius in pixels.")]
        public float size = 3f;
        [Tooltip("Sine: wave height (px). Ring: start radius (px). Sweep: gap size (px).")]
        public float amplitude = 12f;
        [Tooltip("Sine: waves per second. Ring: spin (degrees/s).")]
        public float frequency = 1.5f;
        [Tooltip("Ring: bullets per ring. Sweep: ignored.")]
        public int bulletsPerSpawn = 8;
        [Tooltip("Sine / Horizontal / Sweep: alternate the side each spawn.")]
        public bool alternateSides = true;
    }

    [Tooltip("Inner size of the bullet board in pixels (max ≈ 290 × 96).")]
    public Vector2 boardSize = new Vector2(80f, 80f);
    public float duration = 5f;
    [Tooltip("Optional line the enemy says before attacking.")]
    [TextArea(1, 3)] public string introLine;
    public List<Wave> waves = new List<Wave>();
}
