using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 26. Idle animations for the Ruins NPCs / enemies (art from Tools/ArtGen/npc_art.ps1):
///   - slices Art/Sprites/Anim_&lt;Name&gt;.png (overworld, 1×) and Anim_&lt;Name&gt;_Battle.png (2×)
///     into equal frames, pivot at the bottom center;
///   - fills EnemyData.idleFrames / idleFps / idleBob* of the ENM_* assets;
///   - adds a <see cref="SpriteLoopAnimator"/> to the NPC objects already placed in the level scenes
///     (by name, without rebuilding the level, so hand edits in the scenes are kept).
/// Safe to re-run. Phase2Setup / Phase5Setup call <see cref="ApplyBattleData"/> and <see cref="Attach"/>
/// so rebuilding the data or a level keeps the animations.
/// </summary>
public static class NpcAnimationSetup
{
    private const string SpriteDir = "Assets/_Project/Art/Sprites";
    private const string EnemyDir = "Assets/_Project/Data/Enemies";
    private const string SceneDir = "Assets/_Project/Scenes";

    private class Anim
    {
        public string name;       // Anim_<name>.png
        public int frameWidth;    // overworld frame width in px (battle = 2×)
        public int frames;
        public float fps;
        public bool overworld;    // Anim_<name>.png exists
        public string enemy;      // ENM_<enemy>.asset uses Anim_<name>_Battle.png (null = none)
        public float bobPx;       // battle only
        public float bobPeriod = 1.6f;
    }

    // Must match the frame counts / widths in Tools/ArtGen/npc_art.ps1.
    private static readonly Anim[] Anims =
    {
        new Anim { name = "Dummy",    frameWidth = 20, frames = 2,  fps = 2f, overworld = true,  enemy = "Dummy" },
        new Anim { name = "Wispy",    frameWidth = 16, frames = 4,  fps = 6f, overworld = true,  enemy = "Wispy", bobPx = 2f, bobPeriod = 1.6f },
        new Anim { name = "Golem",    frameWidth = 20, frames = 8,  fps = 4f, overworld = false, enemy = "Golem" },
        new Anim { name = "Bat",      frameWidth = 16, frames = 4,  fps = 8f, overworld = false, enemy = "Bat", bobPx = 2f, bobPeriod = 1.2f },
        new Anim { name = "GolemBat", frameWidth = 40, frames = 16, fps = 8f, overworld = true },
        new Anim { name = "HintNpc",  frameWidth = 14, frames = 2,  fps = 3f, overworld = true },
        new Anim { name = "Knight",   frameWidth = 24, frames = 4,  fps = 4f, overworld = true,  enemy = "Knight" },
        new Anim { name = "Guardian", frameWidth = 30, frames = 4,  fps = 6f, overworld = true,  enemy = "Guardian", bobPx = 1f, bobPeriod = 2.4f },
    };

    // scene, object name, animation
    private static readonly (string scene, string obj, string anim)[] SceneObjects =
    {
        ("Ruins_L01", "Encounter_TestDummy", "Dummy"),
        ("Ruins_L02", "Encounter_Dummy", "Dummy"),
        ("Ruins_L04", "Encounter_Wispy", "Wispy"),
        ("Ruins_L06", "Encounter_GolemBat", "GolemBat"),
        ("Ruins_L08", "Npc_Hint", "HintNpc"),
        ("Ruins_L08", "Encounter_Knight", "Knight"),
        ("Ruins_L10", "Encounter_Guardian", "Guardian"),
    };

    [MenuItem("Tools/Final Gem/26. Apply NPC Animations", false, 26)]
    public static void ApplyAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string startScene = SceneManager.GetActiveScene().path;

        SliceAll();
        ApplyBattleData();

        int done = 0;
        foreach (var group in SceneObjects.GroupBy(o => o.scene))
        {
            string path = $"{SceneDir}/{group.Key}.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                Debug.LogWarning($"[NpcAnimationSetup] Chưa có scene {path}, bỏ qua.");
                continue;
            }
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            foreach (var o in group)
            {
                var go = FindInScene(scene, o.obj);
                if (go == null)
                {
                    Debug.LogWarning($"[NpcAnimationSetup] Không thấy {o.obj} trong {group.Key}, bỏ qua.");
                    continue;
                }
                Attach(go, o.anim);
                done++;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        if (!string.IsNullOrEmpty(startScene)) EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);
        Debug.Log($"[NpcAnimationSetup] Đã gắn hoạt ảnh cho {done} NPC và cập nhật dữ liệu battle.");
    }

    /// <summary>Adds / updates the idle animator on an overworld NPC (its own SpriteRenderer, no bob).</summary>
    public static void Attach(GameObject go, string animName)
    {
        var anim = Anims.First(a => a.name == animName);
        var frames = Frames($"{SpriteDir}/Anim_{anim.name}.png", anim.frames, anim.frameWidth);
        if (frames.Length == 0) return;

        var animator = go.GetComponent<SpriteLoopAnimator>();
        if (animator == null) animator = Undo.AddComponent<SpriteLoopAnimator>(go);
        var so = new SerializedObject(animator);
        so.FindProperty("target").objectReferenceValue = go.GetComponent<SpriteRenderer>();
        var list = so.FindProperty("frames");
        list.arraySize = frames.Length;
        for (int i = 0; i < frames.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
        so.FindProperty("framesPerSecond").floatValue = anim.fps;
        so.FindProperty("bobPx").floatValue = 0f; // the renderer shares the collider's transform
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Fills the idle fields of every ENM_* asset that has battle frames.</summary>
    public static void ApplyBattleData()
    {
        foreach (var anim in Anims.Where(a => a.enemy != null))
        {
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>($"{EnemyDir}/ENM_{anim.enemy}.asset");
            if (data == null) continue;
            data.idleFrames = Frames($"{SpriteDir}/Anim_{anim.name}_Battle.png", anim.frames, anim.frameWidth * 2);
            data.idleFps = anim.fps;
            data.idleBobPx = anim.bobPx;
            data.idleBobPeriod = anim.bobPeriod;
            EditorUtility.SetDirty(data);
        }
        AssetDatabase.SaveAssets();
    }

    private static void SliceAll()
    {
        foreach (var anim in Anims)
        {
            if (anim.overworld) Slice($"{SpriteDir}/Anim_{anim.name}.png", anim.frames, anim.frameWidth);
            if (anim.enemy != null) Slice($"{SpriteDir}/Anim_{anim.name}_Battle.png", anim.frames, anim.frameWidth * 2);
        }
    }

    /// <summary>The sliced frames in order; slices the strip first if needed.</summary>
    private static Sprite[] Frames(string path, int count, int frameWidth)
    {
        var sprites = LoadFrames(path);
        if (sprites.Length != count)
        {
            Slice(path, count, frameWidth);
            sprites = LoadFrames(path);
        }
        if (sprites.Length != count)
            Debug.LogError($"[NpcAnimationSetup] {path}: cần {count} frame, có {sprites.Length}. Chạy lại Tools/ArtGen/npc_art.ps1?");
        return sprites;
    }

    private static Sprite[] LoadFrames(string path) =>
        AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
            .OrderBy(s => int.TryParse(s.name.Substring(s.name.LastIndexOf('_') + 1), out int i) ? i : 0)
            .ToArray();

    private static void Slice(string path, int count, int frameWidth)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError($"[NpcAnimationSetup] Không tìm thấy {path}. Chạy Tools/ArtGen/npc_art.ps1 trước.");
            return;
        }
        TilesetSlicer.ApplyPixelArtSettings(importer, SpriteImportMode.Multiple);
        importer.SaveAndReimport();

        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        string baseName = System.IO.Path.GetFileNameWithoutExtension(path);

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();

        var existingIds = provider.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID);
        var rects = new List<SpriteRect>();
        for (int i = 0; i < count; i++)
        {
            string name = $"{baseName}_{i}";
            rects.Add(new SpriteRect
            {
                name = name,
                rect = new Rect(i * frameWidth, 0, frameWidth, texture.height),
                alignment = SpriteAlignment.BottomCenter,
                pivot = new Vector2(0.5f, 0f),
                spriteID = existingIds.TryGetValue(name, out var id) ? id : GUID.Generate(),
            });
        }
        provider.SetSpriteRects(rects.ToArray());
        var nameProvider = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        nameProvider?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        provider.Apply();
        importer.SaveAndReimport();
    }

    private static GameObject FindInScene(Scene scene, string name)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            var t = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
            if (t != null) return t.gameObject;
        }
        return null;
    }
}
