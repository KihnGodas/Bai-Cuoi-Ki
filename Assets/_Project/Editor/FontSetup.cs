using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// 26. Builds the game font (Resources/Fonts/DialogueFont, loaded by the dialogue box, battle UI and
/// menus) from the Vietnamese pixel font KVN-97 (Assets/_Project/font/kvn-97.ttf).
/// The atlas is baked once with ASCII + the full Vietnamese alphabet + common punctuation and kept
/// Static, so playing never rewrites the asset. Anything else (arrows, ♥...) falls back to
/// LiberationSans SDF. Re-run after replacing the .ttf.
/// KVN-97 is drawn on a 9 px em (caps 8 px): SDF keeps it clean at the current UI sizes; for
/// perfectly crisp pixels use font sizes that are multiples of 9.
/// </summary>
public static class FontSetup
{
    private const string SourcePath = "Assets/_Project/font/kvn-97.ttf";
    private const string FontDir = "Assets/_Project/Resources/Fonts";
    private const string FontPath = FontDir + "/DialogueFont.asset";
    private const string FallbackPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    // 4× the 9 px design grid; padding scales with it.
    private const int SamplingSize = 36;
    private const int Padding = 4;

    private const string Vietnamese =
        "ăâđêôơưĂÂĐÊÔƠƯ" +
        "àảãáạằẳẵắặầẩẫấậèẻẽéẹềểễếệìỉĩíịòỏõóọồổỗốộờởỡớợùủũúụừửữứựỳỷỹýỵ" +
        "ÀẢÃÁẠẰẲẴẮẶẦẨẪẤẬÈẺẼÉẸỀỂỄẾỆÌỈĨÍỊÒỎÕÓỌỒỔỖỐỘỜỞỠỚỢÙỦŨÚỤỪỬỮỨỰỲỶỸÝỴ";
    private const string Punctuation = "“”‘’…–—•·×";

    [MenuItem("Tools/Final Gem/26. Build Dialogue Font (KVN-97)", false, 26)]
    public static void Build()
    {
        var source = AssetDatabase.LoadAssetAtPath<Font>(SourcePath);
        if (source == null)
        {
            EditorUtility.DisplayDialog("Font", $"Không tìm thấy {SourcePath}.", "OK");
            return;
        }
        LevelBuilder.EnsureFolder(FontDir);
        // Loaded by path from Resources at run time, so recreating the asset breaks no reference.
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath) != null) AssetDatabase.DeleteAsset(FontPath);

        var font = TMP_FontAsset.CreateFontAsset(source, SamplingSize, Padding, GlyphRenderMode.SDFAA,
            1024, 1024, AtlasPopulationMode.Dynamic, true);
        font.name = "DialogueFont";
        AssetDatabase.CreateAsset(font, FontPath);

        string ascii = new string(Enumerable.Range(32, 95).Select(c => (char)c).ToArray());
        font.TryAddCharacters(ascii + Vietnamese + Punctuation, out string missing);
        if (!string.IsNullOrEmpty(missing)) Debug.LogWarning($"[FontSetup] KVN-97 thiếu ký tự: {missing}");
        font.atlasPopulationMode = AtlasPopulationMode.Static;

        for (int i = 0; i < font.atlasTextures.Length; i++)
        {
            font.atlasTextures[i].name = $"DialogueFont Atlas {i}";
            AssetDatabase.AddObjectToAsset(font.atlasTextures[i], font);
        }
        font.material.name = "DialogueFont Material";
        AssetDatabase.AddObjectToAsset(font.material, font);

        var fallback = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FallbackPath);
        font.fallbackFontAssetTable = fallback != null ? new List<TMP_FontAsset> { fallback } : new List<TMP_FontAsset>();
        if (fallback == null) Debug.LogWarning("[FontSetup] Không có LiberationSans SDF để làm font dự phòng.");

        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssets();
        Debug.Log($"[FontSetup] Đã tạo {FontPath} ({font.characterTable.Count} ký tự, {font.atlasTextures.Length} atlas).");
    }
}
