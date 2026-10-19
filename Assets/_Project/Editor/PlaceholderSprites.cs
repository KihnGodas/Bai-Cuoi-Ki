using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Writes small placeholder PNGs (until the real art of Phase 6) and imports them as pixel-art
/// sprites (PPU 20, Point filter) with the pivot at the bottom center.
/// An existing file is kept, so a hand-drawn replacement at the same path is never overwritten.
/// </summary>
public static class PlaceholderSprites
{
    /// <param name="pixel">Color of pixel (x, y), y = 0 at the bottom. Return clear for transparent.</param>
    public static Sprite LoadOrCreate(string path, int width, int height, Func<int, int, Color32> pixel)
    {
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++) tex.SetPixel(x, y, pixel(x, y));
        }
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        TilesetSlicer.ApplyPixelArtSettings(importer, SpriteImportMode.Single);
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
