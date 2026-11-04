using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Menu 27: writes placeholder 8-bit audio (WAV) for every <see cref="Sfx"/> and <see cref="Music"/>
/// into Resources/Audio, so the game has sound before the real audio exists.
/// A file is only written when no clip with that name exists yet (any format), so real audio
/// dropped in with the same name is never overwritten. Delete a file to regenerate it.
/// Import settings for everything under Resources/Audio are set by <see cref="AudioImportSettings"/>.
/// </summary>
public static class AudioSetup
{
    public const string Root = "Assets/_Project/Resources/Audio";
    private const int Rate = 22050;

    private enum Wave
    {
        Square,
        Pulse, // 25 % duty: thinner square, used for melodies
        Triangle,
        Saw,
        Noise,
        Sine,
    }

    [MenuItem("Tools/Final Gem/27. Generate Placeholder Audio", false, 27)]
    public static void Generate()
    {
        int written = 0;
        foreach (Sfx s in Enum.GetValues(typeof(Sfx)))
        {
            if (Write($"{Root}/SFX", s.ToString(), () => SfxSamples(s))) written++;
        }
        foreach (Music m in Enum.GetValues(typeof(Music)))
        {
            if (m == Music.None) continue;
            if (Write($"{Root}/Music", m.ToString(), () => MusicSamples(m))) written++;
        }
        AssetDatabase.Refresh();
        Debug.Log($"[AudioSetup] Đã tạo {written} file âm thanh tạm trong {Root} (file đã có được giữ nguyên).");
    }

    private static bool Write(string folder, string clipName, Func<float[]> samples)
    {
        Directory.CreateDirectory(folder);
        bool exists = Directory.GetFiles(folder, clipName + ".*").Any(f => !f.EndsWith(".meta"));
        if (exists) return false;
        WriteWav($"{folder}/{clipName}.wav", samples());
        return true;
    }

    // ================================================================== SFX recipes

    private static float[] SfxSamples(Sfx s)
    {
        switch (s)
        {
            case Sfx.Blip: return Tone(560f, 560f, 0.035f, Wave.Square, 0.22f);
            case Sfx.MenuMove: return Tone(1150f, 1150f, 0.03f, Wave.Pulse, 0.25f);
            case Sfx.MenuSelect: return Concat(Tone(780f, 780f, 0.035f, Wave.Square, 0.25f), Tone(1170f, 1170f, 0.06f, Wave.Square, 0.25f));
            case Sfx.Encounter: return Concat(Tone(440f, 1760f, 0.1f, Wave.Square, 0.3f), Tone(1760f, 1760f, 0.18f, Wave.Triangle, 0.45f));
            case Sfx.Hurt: return Mix(Tone(320f, 110f, 0.18f, Wave.Square, 0.35f), Tone(2500f, 500f, 0.12f, Wave.Noise, 0.25f));
            case Sfx.Slash: return Tone(7000f, 1200f, 0.18f, Wave.Noise, 0.35f);
            case Sfx.EnemyHit: return Mix(Tone(220f, 55f, 0.22f, Wave.Square, 0.35f), Tone(1500f, 300f, 0.1f, Wave.Noise, 0.3f));
            case Sfx.Dust: return Tone(3500f, 250f, 0.7f, Wave.Noise, 0.3f);
            case Sfx.Spare: return Mix(Tone(400f, 1000f, 0.25f, Wave.Triangle, 0.4f), Tone(5000f, 2000f, 0.25f, Wave.Noise, 0.08f));
            case Sfx.Flee: return Tone(300f, 1600f, 0.22f, Wave.Pulse, 0.3f);
            case Sfx.Heal: return Arpeggio(new[] { 72, 76, 79, 84 }, 0.06f, Wave.Triangle, 0.45f, 0.15f);
            case Sfx.LevelUp: return Arpeggio(new[] { 72, 76, 79, 84, 88 }, 0.07f, Wave.Square, 0.28f, 0.25f);
            case Sfx.Save: return Arpeggio(new[] { 88, 95 }, 0.1f, Wave.Triangle, 0.45f, 0.3f);
            case Sfx.Item: return Arpeggio(new[] { 79, 84 }, 0.06f, Wave.Square, 0.25f, 0.12f);
            case Sfx.Push: return Tone(500f, 200f, 0.14f, Wave.Noise, 0.22f);
            case Sfx.Thud: return Mix(Tone(130f, 40f, 0.3f, Wave.Sine, 0.8f), Tone(400f, 100f, 0.12f, Wave.Noise, 0.3f));
            case Sfx.Crack: return Concat(Tone(3500f, 2500f, 0.04f, Wave.Noise, 0.4f), Silence(0.03f), Tone(2000f, 1200f, 0.05f, Wave.Noise, 0.35f));
            case Sfx.Collapse: return Mix(Tone(900f, 80f, 0.55f, Wave.Noise, 0.35f), Tone(100f, 30f, 0.55f, Wave.Sine, 0.7f));
            case Sfx.Ignite: return Tone(800f, 4500f, 0.3f, Wave.Noise, 0.25f);
            case Sfx.Door: return Mix(Tone(95f, 70f, 0.4f, Wave.Saw, 0.25f), Tone(250f, 150f, 0.4f, Wave.Noise, 0.2f));
            case Sfx.Click: return Concat(Tone(1600f, 1600f, 0.015f, Wave.Square, 0.25f), Tone(900f, 900f, 0.025f, Wave.Square, 0.2f));
            case Sfx.Relic: return Arpeggio(new[] { 76, 83 }, 0.08f, Wave.Triangle, 0.45f, 0.15f);
            case Sfx.Solved: return Arpeggio(new[] { 79, 83, 86, 91 }, 0.09f, Wave.Triangle, 0.5f, 0.4f);
            case Sfx.HeartBreak: return Concat(Tone(4000f, 2500f, 0.05f, Wave.Noise, 0.45f), Mix(Tone(500f, 120f, 0.3f, Wave.Square, 0.3f), Tone(4000f, 800f, 0.35f, Wave.Noise, 0.3f)));
            default: return Silence(0.05f);
        }
    }

    // ================================================================== Music recipes

    private class Song
    {
        public float bpm;
        public int root;        // MIDI note of the key's tonic (octave 3)
        public int[] scale;     // semitones from the tonic
        public int[] chords;    // scale degree of each bar's chord (0-based), repeated over the song
        public int bars = 8;
        public float density;   // chance of a melody note on each eighth
        public Wave lead = Wave.Pulse;
        public Wave pad = Wave.Triangle;
        public bool drums;
        public bool drivingBass; // eighth-note bass instead of half notes
        public bool arpeggio;    // chord arpeggio in 16ths under the melody
        public int seed;
    }

    private static readonly int[] Minor = { 0, 2, 3, 5, 7, 8, 10 };
    private static readonly int[] Major = { 0, 2, 4, 5, 7, 9, 11 };
    private static readonly int[] HarmonicMinor = { 0, 2, 3, 5, 7, 8, 11 };

    private static Song SongFor(Music m)
    {
        switch (m)
        {
            case Music.Menu: return new Song { bpm = 80f, root = 57, scale = Minor, chords = new[] { 0, 5, 2, 6 }, density = 0.35f, lead = Wave.Triangle, arpeggio = true, seed = 1 };
            case Music.Ruins: return new Song { bpm = 92f, root = 50, scale = Minor, chords = new[] { 0, 3, 5, 4 }, density = 0.45f, arpeggio = true, seed = 7 };
            case Music.Battle: return new Song { bpm = 150f, root = 52, scale = Minor, chords = new[] { 0, 5, 6, 0 }, density = 0.75f, lead = Wave.Square, drums = true, drivingBass = true, seed = 12 };
            case Music.MiniBoss: return new Song { bpm = 138f, root = 48, scale = HarmonicMinor, chords = new[] { 0, 6, 5, 4 }, density = 0.7f, lead = Wave.Square, drums = true, drivingBass = true, seed = 21 };
            case Music.Boss: return new Song { bpm = 165f, root = 54, scale = HarmonicMinor, chords = new[] { 0, 3, 4, 0, 5, 3, 4, 4 }, density = 0.85f, lead = Wave.Square, drums = true, drivingBass = true, arpeggio = true, seed = 33 };
            case Music.GameOver: return new Song { bpm = 60f, root = 48, scale = Major, chords = new[] { 0, 5, 3, 4 }, bars = 4, density = 0.3f, lead = Wave.Triangle, seed = 4 };
            default: return new Song { bpm = 84f, root = 53, scale = Major, chords = new[] { 0, 4, 5, 3 }, density = 0.4f, arpeggio = true, seed = 9 };
        }
    }

    /// <summary>
    /// A seamless loop: bass on the chord roots, optional 16th arpeggio, a melody built from a
    /// 2-bar motif placed on each bar's chord, and optional kick / snare / hi-hat.
    /// </summary>
    private static float[] MusicSamples(Music m)
    {
        var song = SongFor(m);
        var rng = new System.Random(song.seed);
        float beat = 60f / song.bpm;
        float eighth = beat * 0.5f;
        int length = Mathf.RoundToInt(song.bars * 4 * beat * Rate);
        var buffer = new float[length];

        // Motif: 16 eighths of scale offsets from the chord root (-1 = rest). Strong beats use chord tones.
        var motif = new int[16];
        for (int i = 0; i < motif.Length; i++)
        {
            bool strong = i % 2 == 0;
            if (rng.NextDouble() > song.density && i != 0) { motif[i] = -1; continue; }
            motif[i] = strong ? new[] { 0, 2, 4, 7 }[rng.Next(4)] : rng.Next(0, 8);
        }

        for (int bar = 0; bar < song.bars; bar++)
        {
            int degree = song.chords[bar % song.chords.Length];
            float barStart = bar * 4 * beat;

            // Bass (octave 2–3)
            int bassNote = song.root - 12 + Degree(song, degree);
            if (song.drivingBass)
            {
                for (int i = 0; i < 8; i++) AddNote(buffer, barStart + i * eighth, eighth * 0.8f, bassNote + (i % 2 == 1 ? 12 : 0), Wave.Triangle, 0.5f);
            }
            else
            {
                for (int i = 0; i < 2; i++) AddNote(buffer, barStart + i * 2f * beat, beat * 1.8f, bassNote, Wave.Triangle, 0.5f);
            }

            // Arpeggio (octave 4): chord tones 1-3-5-3 in 16ths.
            if (song.arpeggio)
            {
                int[] arp = { 0, 2, 4, 2 };
                for (int i = 0; i < 16; i++)
                {
                    int note = song.root + 12 + Degree(song, degree + arp[i % 4]);
                    AddNote(buffer, barStart + i * beat * 0.25f, beat * 0.2f, note, song.pad, 0.12f);
                }
            }

            // Melody (octave 5): motif half for this bar, last bar ends on the tonic for the loop.
            for (int i = 0; i < 8; i++)
            {
                int step = motif[(bar % 2) * 8 + i];
                if (bar == song.bars - 1 && i >= 6) step = i == 6 ? 0 : -1;
                if (step < 0) continue;
                int note = song.root + 24 + Degree(song, (bar == song.bars - 1 && i == 6 ? 0 : degree) + step);
                int length8 = i < 7 && motif[(bar % 2) * 8 + i + 1] < 0 ? 2 : 1; // hold into a rest
                AddNote(buffer, barStart + i * eighth, eighth * length8 * 0.85f, note, song.lead, 0.2f);
            }

            if (!song.drums) continue;
            for (int i = 0; i < 8; i++)
            {
                float t = barStart + i * eighth;
                if (i == 0 || i == 4 || (song.drivingBass && i == 5 && bar % 2 == 1)) Mix(buffer, t, Tone(150f, 40f, 0.12f, Wave.Sine, 0.8f));
                if (i == 2 || i == 6) Mix(buffer, t, Tone(3000f, 1500f, 0.1f, Wave.Noise, 0.35f));
                Mix(buffer, t, Tone(9000f, 9000f, 0.025f, Wave.Noise, 0.08f));
            }
        }

        Normalize(buffer, 0.8f);
        return buffer;
    }

    /// <summary>Semitones from the tonic for a scale degree (wraps into higher octaves).</summary>
    private static int Degree(Song song, int degree)
    {
        int n = song.scale.Length;
        int octave = Mathf.FloorToInt((float)degree / n);
        return song.scale[((degree % n) + n) % n] + octave * 12;
    }

    private static void AddNote(float[] buffer, float start, float duration, int midi, Wave wave, float volume)
    {
        float f = 440f * Mathf.Pow(2f, (midi - 69) / 12f);
        Mix(buffer, start, Tone(f, f, duration, wave, volume));
    }

    // ================================================================== Synth

    private static float[] Tone(float f0, float f1, float duration, Wave wave, float volume)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(duration * Rate));
        var s = new float[n];
        var rng = new System.Random(n ^ (int)f0);
        double phase = 0;
        float noise = 0f;
        int attack = Mathf.Min(n / 4, Rate / 400);     // 2.5 ms
        int release = Mathf.Max(1, Mathf.RoundToInt(n * 0.3f));
        for (int i = 0; i < n; i++)
        {
            float k = (float)i / n;
            float f = Mathf.Lerp(f0, f1, k);
            double prev = phase;
            phase += f / Rate;
            float p = (float)(phase - Math.Floor(phase));
            float v;
            switch (wave)
            {
                case Wave.Square: v = p < 0.5f ? 1f : -1f; break;
                case Wave.Pulse: v = p < 0.25f ? 1f : -1f; break;
                case Wave.Triangle: v = 4f * Mathf.Abs(p - 0.5f) - 1f; break;
                case Wave.Saw: v = 2f * p - 1f; break;
                case Wave.Sine: v = Mathf.Sin(p * Mathf.PI * 2f); break;
                default:
                    // Sample-and-hold noise: a new random value every cycle, so f sets its "pitch".
                    if (Math.Floor(phase) != Math.Floor(prev) || i == 0) noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                    v = noise;
                    break;
            }
            float env = 1f;
            if (i < attack) env = (float)i / attack;
            else if (i > n - release) env = (float)(n - i) / release;
            s[i] = v * env * volume;
        }
        return s;
    }

    private static float[] Silence(float duration) => new float[Mathf.RoundToInt(duration * Rate)];

    private static float[] Arpeggio(int[] midi, float step, Wave wave, float volume, float lastHold)
    {
        var parts = new List<float[]>();
        for (int i = 0; i < midi.Length; i++)
        {
            float f = 440f * Mathf.Pow(2f, (midi[i] - 69) / 12f);
            parts.Add(Tone(f, f, i == midi.Length - 1 ? lastHold : step, wave, volume));
        }
        return Concat(parts.ToArray());
    }

    private static float[] Concat(params float[][] parts)
    {
        var result = new float[parts.Sum(p => p.Length)];
        int at = 0;
        foreach (var p in parts)
        {
            Array.Copy(p, 0, result, at, p.Length);
            at += p.Length;
        }
        return result;
    }

    private static float[] Mix(float[] a, float[] b)
    {
        var result = new float[Mathf.Max(a.Length, b.Length)];
        for (int i = 0; i < result.Length; i++) result[i] = (i < a.Length ? a[i] : 0f) + (i < b.Length ? b[i] : 0f);
        return result;
    }

    /// <summary>Adds <paramref name="sound"/> at <paramref name="start"/> s; what passes the end is cut.</summary>
    private static void Mix(float[] buffer, float start, float[] sound)
    {
        int at = Mathf.RoundToInt(start * Rate);
        for (int i = 0; i < sound.Length && at + i < buffer.Length; i++) buffer[at + i] += sound[i];
    }

    private static void Normalize(float[] buffer, float peak)
    {
        float max = 0f;
        foreach (var s in buffer) max = Mathf.Max(max, Mathf.Abs(s));
        if (max <= 0f) return;
        float k = peak / max;
        for (int i = 0; i < buffer.Length; i++) buffer[i] *= k;
    }

    private static void WriteWav(string path, float[] samples)
    {
        using (var w = new BinaryWriter(File.Create(path)))
        {
            int dataBytes = samples.Length * 2;
            w.Write(new[] { 'R', 'I', 'F', 'F' });
            w.Write(36 + dataBytes);
            w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
            w.Write(16);            // fmt chunk size
            w.Write((short)1);      // PCM
            w.Write((short)1);      // mono
            w.Write(Rate);
            w.Write(Rate * 2);      // byte rate
            w.Write((short)2);      // block align
            w.Write((short)16);     // bits per sample
            w.Write(new[] { 'd', 'a', 't', 'a' });
            w.Write(dataBytes);
            foreach (var s in samples) w.Write((short)Mathf.RoundToInt(Mathf.Clamp(s, -1f, 1f) * short.MaxValue));
        }
    }
}

/// <summary>
/// Import settings for Resources/Audio, also for real audio dropped in later:
/// SFX are decompressed on load (no delay when played), music is streamed (little memory).
/// </summary>
public class AudioImportSettings : AssetPostprocessor
{
    private void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith(AudioSetup.Root)) return;
        var importer = (AudioImporter)assetImporter;
        bool music = assetPath.Contains("/Music/");
        importer.forceToMono = !music;
        importer.loadInBackground = music;
        var settings = importer.defaultSampleSettings;
        settings.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat = music ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
        settings.quality = 0.6f;
        importer.defaultSampleSettings = settings;
    }
}
