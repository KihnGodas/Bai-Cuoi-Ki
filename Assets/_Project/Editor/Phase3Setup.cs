using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Phase 3 (RPG systems & data) setup, run after menus 1 → 10:
///  11. Build the item assets (GDD items of the Ruins) and Resources/ItemDatabase (every ItemData
///      in the project, so saves can load items by id). Re-run after adding a new item.
///  12. Put a campfire Save Point and a test chest in Room 1 of Ruins_L01.
///  Delete Save File: start fresh from Boot.
/// </summary>
public static class Phase3Setup
{
    private const string ItemDir = "Assets/_Project/Data/Items";
    private const string ResourcesDir = "Assets/_Project/Resources";
    private const string DatabasePath = ResourcesDir + "/" + ItemDatabase.ResourcePath + ".asset";
    private const string SpriteDir = "Assets/_Project/Art/Sprites";

    // ---------------------------------------------------------------- 11. Items

    [MenuItem("Tools/Final Gem/11. Build Item Data", false, 11)]
    public static void BuildItemData()
    {
        EnsureFolder(ItemDir);
        EnsureFolder(ResourcesDir);

        Item("ITM_RockCandy", "rock_candy", "Kẹo Đá", ItemType.Consumable,
            "* Một viên kẹo cứng như đá.\n* Hồi 10 HP.", heal: 10);
        Item("ITM_AncientCookie", "ancient_cookie", "Bánh Quy Cổ Đại", ItemType.Consumable,
            "* Chiếc bánh quy từ thời xa xưa.\n* Hồi toàn bộ HP.", healFull: true);
        Item("ITM_CrystalHeart", "crystal_heart", "Trái Tim Pha Lê Nhỏ", ItemType.Consumable,
            "* Một trái tim pha lê lấp lánh.\n* Hồi 20 HP.", heal: 20);
        Item("ITM_ToyKnife", "toy_knife", "Dao Đồ Chơi", ItemType.Weapon,
            "* Một con dao bằng nhựa.\n* +3 AT.", attack: 3);
        Item("ITM_OldRibbon", "old_ribbon", "Dải Ruy Băng Cũ", ItemType.Armor,
            "* Dải ruy băng đã sờn màu.\n* +2 DF.", defense: 2);
        Item("ITM_AncientKey", "ancient_key", "Chìa Khoá Cổ", ItemType.Key,
            "* Chiếc chìa khoá cổ phủ đầy bụi.\n* Chắc hẳn nó mở một cánh cửa nào đó.");

        // Database = every ItemData in the project (also the ones made by hand).
        var db = AssetDatabase.LoadAssetAtPath<ItemDatabase>(DatabasePath);
        if (db == null)
        {
            db = ScriptableObject.CreateInstance<ItemDatabase>();
            AssetDatabase.CreateAsset(db, DatabasePath);
        }
        db.items.Clear();
        var seen = new HashSet<string>();
        foreach (var guid in AssetDatabase.FindAssets("t:ItemData"))
        {
            var item = AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(guid));
            if (item == null) continue;
            if (string.IsNullOrEmpty(item.id) || !seen.Add(item.id))
            {
                Debug.LogError($"[Phase3Setup] Item '{item.name}' thiếu id hoặc trùng id '{item.id}'.", item);
                continue;
            }
            db.items.Add(item);
        }
        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Phase3Setup] ItemDatabase: {db.items.Count} vật phẩm.");
    }

    // ---------------------------------------------------------------- 12. Save point + chest in L01

    [MenuItem("Tools/Final Gem/12. Add Save Point + Test Chest to Ruins_L01", false, 12)]
    public static void AddSavePointAndChest()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "Ruins_L01")
        {
            EditorUtility.DisplayDialog("Save Point", "Hãy mở scene Ruins_L01 trước.", "OK");
            return;
        }
        var root = GameObject.Find("Gameplay");
        var candy = AssetDatabase.LoadAssetAtPath<ItemData>(ItemDir + "/ITM_RockCandy.asset");
        if (root == null || candy == null)
        {
            EditorUtility.DisplayDialog("Save Point", "Chạy menu 7 (Setup Ruins_L01) và menu 11 (Item Data) trước.", "OK");
            return;
        }

        // Room 1 floor is x 0..13, y 0..8 (sign at 3.5,6 / pillar at 11,6 / start at 3.5,4).
        var fire = Child(root, "SavePoint_Campfire");
        fire.transform.position = new Vector3(7.5f, 6.5f, 0f);
        Renderer(fire, CampfireSprite());
        Collider(fire, new Vector2(0.8f, 0.4f));
        var save = new SerializedObject(GetOrAdd<SavePoint>(fire));
        save.FindProperty("locationName").stringValue = "Tàn tích - Lối vào";
        save.FindProperty("spawnId").stringValue = "campfire";
        save.ApplyModifiedProperties();

        var spawn = Child(root, "Spawn_campfire");
        spawn.transform.position = new Vector3(7.5f, 5.2f, 0f);
        var sp = new SerializedObject(GetOrAdd<SpawnPoint>(spawn));
        sp.FindProperty("id").stringValue = "campfire";
        sp.FindProperty("facing").vector2IntValue = Vector2Int.up;
        sp.ApplyModifiedProperties();

        var chest = Child(root, "Chest_Test");
        chest.transform.position = new Vector3(1.5f, 1.5f, 0f);
        Renderer(chest, ChestSprite(false));
        Collider(chest, new Vector2(0.9f, 0.5f));
        var pickup = new SerializedObject(GetOrAdd<ItemPickup>(chest));
        pickup.FindProperty("flagId").stringValue = "L01_TestChest";
        pickup.FindProperty("gold").intValue = 10;
        pickup.FindProperty("hideWhenTaken").boolValue = false;
        pickup.FindProperty("openedSprite").objectReferenceValue = ChestSprite(true);
        var items = pickup.FindProperty("items");
        string[] ids = { "ITM_RockCandy", "ITM_ToyKnife", "ITM_OldRibbon" };
        items.arraySize = ids.Length;
        for (int i = 0; i < ids.Length; i++)
        {
            items.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<ItemData>($"{ItemDir}/{ids[i]}.asset");
        }
        pickup.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("[Phase3Setup] Đã đặt đống lửa + rương test trong Room 1. Nhớ Save scene (Ctrl+S).");
    }

    // ---------------------------------------------------------------- Save file

    [MenuItem("Tools/Final Gem/Delete Save File", false, 100)]
    public static void DeleteSave()
    {
        if (!SaveSystem.HasSave)
        {
            EditorUtility.DisplayDialog("Save", $"Chưa có file save.\n{SaveSystem.FilePath}", "OK");
            return;
        }
        if (EditorUtility.DisplayDialog("Save", $"Xoá file save?\n{SaveSystem.FilePath}", "Xoá", "Huỷ"))
        {
            SaveSystem.Delete();
            Debug.Log("[Phase3Setup] Đã xoá file save.");
        }
    }

    // ---------------------------------------------------------------- Helpers

    private static void Item(string assetName, string id, string displayName, ItemType type, string description,
        int heal = 0, bool healFull = false, int attack = 0, int defense = 0)
    {
        string path = $"{ItemDir}/{assetName}.asset";
        var item = AssetDatabase.LoadAssetAtPath<ItemData>(path);
        if (item == null)
        {
            item = ScriptableObject.CreateInstance<ItemData>();
            AssetDatabase.CreateAsset(item, path);
        }
        item.id = id;
        item.displayName = displayName;
        item.type = type;
        item.description = description;
        item.healAmount = heal;
        item.healFull = healFull;
        item.attack = attack;
        item.defense = defense;
        EditorUtility.SetDirty(item);
    }

    /// <summary>20×20: two crossed logs and a flame.</summary>
    private static Sprite CampfireSprite()
    {
        var log = new Color32(110, 70, 35, 255);
        var flame = new Color32(255, 140, 30, 255);
        var core = new Color32(255, 230, 90, 255);
        return PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_Campfire.png", 20, 20, (x, y) =>
        {
            if (y <= 3 && x >= 2 && x <= 17 && (System.Math.Abs(x - 9.5f - (y - 1.5f) * 2f) < 3f || System.Math.Abs(x - 9.5f + (y - 1.5f) * 2f) < 3f)) return log;
            float dx = (x - 9.5f) / 5f, dy = (y - 4f) / 13f;
            if (y >= 3 && dx * dx + dy * dy <= 1f && System.Math.Abs(x - 9.5f) <= 6f - (y - 3) * 0.4f)
            {
                return System.Math.Abs(x - 9.5f) <= 2.5f - (y - 3) * 0.15f && y <= 12 ? core : flame;
            }
            return new Color32(0, 0, 0, 0);
        });
    }

    /// <summary>20×16 chest, closed or open.</summary>
    private static Sprite ChestSprite(bool open)
    {
        var wood = new Color32(150, 95, 45, 255);
        var dark = new Color32(80, 50, 25, 255);
        var gold = new Color32(240, 200, 60, 255);
        string path = $"{SpriteDir}/Placeholder_Chest{(open ? "Open" : "")}.png";
        return PlaceholderSprites.LoadOrCreate(path, 20, 16, (x, y) =>
        {
            if (x < 2 || x > 17) return new Color32(0, 0, 0, 0);
            if (open && y >= 9) return y >= 13 ? wood : new Color32(20, 12, 6, 255); // lid up, dark inside
            if (y > 13) return new Color32(0, 0, 0, 0);
            if (x == 2 || x == 17 || y == 0 || y == 8) return dark;
            if (!open && x >= 9 && x <= 10 && y >= 6 && y <= 9) return gold;
            return wood;
        });
    }

    private static void Renderer(GameObject go, Sprite sprite)
    {
        var sr = GetOrAdd<SpriteRenderer>(go);
        sr.sprite = sprite;
        sr.sortingLayerName = "Objects";
        sr.spriteSortPoint = SpriteSortPoint.Pivot;
    }

    private static void Collider(GameObject go, Vector2 size)
    {
        var box = GetOrAdd<BoxCollider2D>(go);
        box.size = size;
        box.offset = new Vector2(0f, size.y * 0.5f);
    }

    private static GameObject Child(GameObject parent, string name)
    {
        var t = parent.transform.Find(name);
        if (t != null) return t.gameObject;
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        Undo.RegisterCreatedObjectUndo(go, "Phase 3 Setup");
        return go;
    }

    // Not "GetComponent() ?? Add()": in the Editor a missing component is a fake-null object.
    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : Undo.AddComponent<T>(go);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }
}
