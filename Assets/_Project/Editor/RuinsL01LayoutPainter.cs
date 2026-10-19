using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>
/// Paints a starting layout for Level 1 "Cú Ngã Vào Tàn Tích" (GDD) into the open Ruins_L01 scene:
///   Room 1 (x 0..13): landing room with a flower bed, sign and the start of the path.
///   Corridor (x 14..19) leading east.
///   Room 2 (x 20..29): dark corridor with a floor switch and the closed stone door to the North.
/// Collision is generated automatically around every floor cell. Re-running repaints from scratch.
/// This is a starting point — tweak it afterwards with the Tile Palette.
/// </summary>
public static class RuinsL01LayoutPainter
{
    private const string RuleTileDir = "Assets/_Project/Art/Tilesets/Ruins/RuleTiles";
    private const string PrefabDir = "Assets/_Project/Prefabs/Environment";

    [MenuItem("Tools/Final Gem/4. Paint Ruins_L01 Layout", false, 4)]
    public static void Paint()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "Ruins_L01")
        {
            EditorUtility.DisplayDialog("Paint Ruins_L01", "Hãy mở scene Ruins_L01 trước.", "OK");
            return;
        }

        var floorTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Floor.asset");
        var pathTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Path.asset");
        var wallTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Wall.asset");
        var wallDarkTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_WallDark.asset");
        var flowerTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Flowers.asset");
        var collisionTile = Load<TileBase>("Assets/_Project/Art/Tilesets/Ruins/Tiles/T_Collision.asset");
        var gridPrefab = Load<GameObject>(RuinsRuleTileBuilder.RoomGridPrefabPath);
        if (floorTile == null || pathTile == null || wallTile == null || wallDarkTile == null
            || flowerTile == null || collisionTile == null || gridPrefab == null)
        {
            EditorUtility.DisplayDialog("Paint Ruins_L01",
                "Thiếu Rule Tile hoặc prefab. Chạy lần lượt menu 1 → 2 → 3 trong Tools/Final Gem trước.", "OK");
            return;
        }

        RemoveEmptyPlaceholder("Room_TODO_Phase1");

        var root = GameObject.Find("RoomGrid_L01");
        if (root != null) Undo.DestroyObjectImmediate(root);
        root = (GameObject)PrefabUtility.InstantiatePrefab(gridPrefab, scene);
        root.name = "RoomGrid_L01";
        Undo.RegisterCreatedObjectUndo(root, "Paint Ruins_L01");

        var floor = Child<Tilemap>(root, "TM_Floor");
        var detail = Child<Tilemap>(root, "TM_FloorDetail");
        var walls = Child<Tilemap>(root, "TM_Walls");
        var collision = Child<Tilemap>(root, "TM_Collision");

        var floorCells = new HashSet<Vector3Int>();
        void FloorRect(int x0, int y0, int x1, int y1) => Fill(floor, floorTile, x0, y0, x1, y1, floorCells);
        void WallRect(TileBase wall, int x0, int y0, int x1, int y1)
        {
            Fill(walls, wall, x0, y0, x1, y1);
            // Floor underneath walls (not walkable) so the floor Rule Tile only chamfers corners facing the void.
            Fill(floor, floorTile, x0, y0, x1, y1);
        }

        // Room 1 — landing room
        FloorRect(0, 0, 13, 8);
        WallRect(wallTile, 0, 9, 13, 11);
        // Corridor
        FloorRect(14, 3, 19, 6);
        WallRect(wallTile, 14, 7, 19, 9);
        // Room 2 — dark corridor, door on the North wall (x 24..25)
        FloorRect(20, 0, 29, 10);
        WallRect(wallDarkTile, 20, 11, 29, 13);

        // Path (same tilemap as floor so the Rule Tiles can blend): 2 tiles wide, ends at the door.
        Fill(floor, pathTile, 5, 3, 25, 4);
        Fill(floor, pathTile, 24, 5, 25, 10);

        // Flower bed where the girl lands.
        Fill(detail, flowerTile, 2, 3, 4, 4);

        // Collision: every non-floor cell touching the playable area.
        foreach (var c in floorCells)
        {
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                var n = new Vector3Int(c.x + dx, c.y + dy, 0);
                if (!floorCells.Contains(n)) collision.SetTile(n, collisionTile);
            }
        }

        // Props (prefab pivot = bottom-center).
        Place(root, "Sign", new Vector3(3.5f, 6f));
        Place(root, "PillarBroken", new Vector3(11f, 6f));
        Place(root, "FloorButton", new Vector3(27.5f, 7f));
        Place(root, "Door", new Vector3(25f, 11f));

        // Spawn points, player, room bounds and the sign dialogue live outside RoomGrid_L01:
        // run "7. Setup Ruins_L01 Gameplay" (Phase1Setup) again after repainting.

        var cam = Camera.main;
        if (cam != null)
        {
            Undo.RecordObject(cam.transform, "Paint Ruins_L01");
            cam.transform.position = new Vector3(7f, 6f, cam.transform.position.z);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("[RuinsL01LayoutPainter] Đã vẽ layout Ruins_L01. Nhớ Save scene (Ctrl+S).");
    }

    private static void Fill(Tilemap map, TileBase tile, int x0, int y0, int x1, int y1,
        HashSet<Vector3Int> record = null)
    {
        for (int x = x0; x <= x1; x++)
        for (int y = y0; y <= y1; y++)
        {
            var cell = new Vector3Int(x, y, 0);
            map.SetTile(cell, tile);
            record?.Add(cell);
        }
    }

    private static void Place(GameObject root, string prefabName, Vector3 position)
    {
        var prefab = Load<GameObject>($"{PrefabDir}/{prefabName}.prefab");
        if (prefab == null) return;
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform);
        go.transform.position = position;
    }

    private static void RemoveEmptyPlaceholder(string name)
    {
        var go = GameObject.Find(name);
        // Only remove the Phase 0 placeholder if nothing has been added to it yet.
        if (go != null && go.transform.childCount == 0 && go.GetComponents<Component>().Length == 1)
        {
            Undo.DestroyObjectImmediate(go);
        }
    }

    private static T Child<T>(GameObject root, string name) where T : Component
    {
        return root.transform.Find(name).GetComponent<T>();
    }

    private static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);
}
