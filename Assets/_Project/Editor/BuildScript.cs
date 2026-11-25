using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Phase 7 reproducible Windows x64 build (Mono). Run from the menu or from the command line:
///   Unity.exe -batchmode -quit -projectPath &lt;project&gt; -executeMethod BuildScript.BuildFromCommandLine
/// Output goes to Builds/Windows/v&lt;version&gt;/Final Gem.exe.
/// </summary>
public static class BuildScript
{
    private const string IconPath = "Assets/_Project/Art/AppIcon.png";
    private const string Company = "FinalGem";
    private const string Product = "Final Gem";
    private const string Version = "1.0.0";

    private static readonly string[] RequiredScenes =
    {
        "Assets/_Project/Scenes/Boot.unity",
        "Assets/_Project/Scenes/MainMenu.unity",
        "Assets/_Project/Scenes/Ruins_L01.unity",
        "Assets/_Project/Scenes/Battle.unity",
        "Assets/_Project/Scenes/Puzzle_Test.unity",
        "Assets/_Project/Scenes/Ruins_L02.unity",
        "Assets/_Project/Scenes/Ruins_L03.unity",
        "Assets/_Project/Scenes/Ruins_L04.unity",
        "Assets/_Project/Scenes/Ruins_L05.unity",
        "Assets/_Project/Scenes/Ruins_L06.unity",
        "Assets/_Project/Scenes/Ruins_L07.unity",
        "Assets/_Project/Scenes/Ruins_L08.unity",
        "Assets/_Project/Scenes/Ruins_L09.unity",
        "Assets/_Project/Scenes/Ruins_L10.unity",
        "Assets/_Project/Scenes/Demo_End.unity",
    };

    [MenuItem("Tools/Final Gem/Build Windows x64", false, 41)]
    public static void BuildWindows() => Run(exitWhenDone: false);

    public static void BuildFromCommandLine() => Run(exitWhenDone: true);

    private static void Run(bool exitWhenDone)
    {
        int exitCode = 0;
        try
        {
            exitCode = Build() ? 0 : 1;
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            exitCode = 1;
        }

        if (exitWhenDone) EditorApplication.Exit(exitCode);
    }

    private static bool Build()
    {
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (!scenes.SequenceEqual(RequiredScenes))
        {
            Debug.LogError(
                $"[Build] Build Settings phải có đúng {RequiredScenes.Length} scene theo thứ tự Phase 7.\n" +
                $"Hiện tại ({scenes.Length}):\n" + string.Join("\n", scenes));
            return false;
        }

        PlayerSettings.companyName = Company;
        PlayerSettings.productName = Product;
        PlayerSettings.bundleVersion = Version;
        PlayerSettings.runInBackground = true;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        ApplyIcon();

        string outputDir = Path.GetFullPath(Path.Combine("Builds", "Windows", "v" + Version));
        Directory.CreateDirectory(outputDir);
        string exePath = Path.Combine(outputDir, Product + ".exe");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log($"[Build] {summary.result}: {exePath} ({summary.totalSize / (1024f * 1024f):0.0} MB, " +
                  $"{summary.totalTime.TotalSeconds:0}s, {summary.totalErrors} error(s), {summary.totalWarnings} warning(s))");

        if (summary.result != BuildResult.Succeeded) return false;

        EditorUtility.RevealInFinder(exePath);
        return true;
    }

    private static void ApplyIcon()
    {
        var importer = AssetImporter.GetAtPath(IconPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.isReadable = true;
            importer.maxTextureSize = 1024;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
        }

        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        if (icon == null)
        {
            Debug.LogWarning($"[Build] Không tìm thấy icon '{IconPath}', build sẽ dùng icon mặc định.");
            return;
        }

        // Standalone expects one texture per icon size; reuse the same 1024px art for every slot.
        var sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Application);
        var icons = new Texture2D[sizes.Length];
        for (int i = 0; i < icons.Length; i++) icons[i] = icon;
        PlayerSettings.SetIcons(NamedBuildTarget.Standalone, icons, IconKind.Application);
        Debug.Log($"[Build] App icon: {IconPath} ({icons.Length} size(s))");
    }
}
