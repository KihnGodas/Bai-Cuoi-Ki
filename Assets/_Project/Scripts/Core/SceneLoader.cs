using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads overworld scenes behind a fade and remembers which <see cref="SpawnPoint"/> the player
/// should appear at. Also handles same-scene teleports (doors between rooms of one level).
/// Player input is locked for the whole transition.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    /// <summary>Spawn id the next loaded scene should place the player at.</summary>
    public static string PendingSpawnId { get; private set; } = SpawnPoint.DefaultId;

    // Exact position to restore instead of a spawn point (coming back from a battle).
    private static bool hasPendingPosition;
    private static Vector2 pendingPosition;
    private static Vector2Int pendingFacing;

    public bool IsBusy { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        PendingSpawnId = SpawnPoint.DefaultId;
        hasPendingPosition = false;
    }

    /// <summary>Called by the player on scene load: the exact position to restore, if any.</summary>
    public static bool TryTakePendingPosition(out Vector2 position, out Vector2Int facing)
    {
        position = pendingPosition;
        facing = pendingFacing;
        bool had = hasPendingPosition;
        hasPendingPosition = false;
        return had;
    }

    public void LoadScene(string sceneName, string spawnId = null)
    {
        if (IsBusy || !CanLoad(sceneName)) return;
        hasPendingPosition = false;
        StartCoroutine(LoadRoutine(sceneName, string.IsNullOrEmpty(spawnId) ? SpawnPoint.DefaultId : spawnId));
    }

    /// <summary>Loads a scene and puts the player at an exact position (e.g. back from a battle).</summary>
    public void LoadScene(string sceneName, Vector2 position, Vector2Int facing)
    {
        if (IsBusy || !CanLoad(sceneName)) return;
        hasPendingPosition = true;
        pendingPosition = position;
        pendingFacing = facing;
        StartCoroutine(LoadRoutine(sceneName, SpawnPoint.DefaultId));
    }

    // An exit to a level that is not built yet (or not in Build Settings) must not leave a black screen.
    private static bool CanLoad(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName)) return true;
        Debug.LogWarning($"[SceneLoader] Scene '{sceneName}' chưa có hoặc chưa nằm trong Build Settings.");
        return false;
    }

    /// <summary>Encounter flash, then loads the Battle scene. The player returns to where they stand now.</summary>
    public void StartBattle(Encounter encounter, PlayerController player)
    {
        if (IsBusy || encounter == null || encounter.enemies.Count == 0) return;
        BattleContext.Begin(encounter, SceneManager.GetActiveScene().name, player.transform.position, player.Facing);
        StartCoroutine(BattleRoutine());
    }

    /// <summary>Back to the overworld scene and position the current battle started from.</summary>
    public void ReturnFromBattle()
    {
        string scene = BattleContext.ReturnScene;
        var position = BattleContext.ReturnPosition;
        var facing = BattleContext.ReturnFacing;
        BattleContext.End();

        if (string.IsNullOrEmpty(scene))
        {
            Debug.LogWarning("[SceneLoader] Battle không có scene để quay về (đang test thẳng scene Battle?).");
            return;
        }
        LoadScene(scene, position, facing);
    }

    private IEnumerator BattleRoutine()
    {
        IsBusy = true;
        GameInput.Lock(this);

        // Classic encounter blink: the music cuts out.
        AudioManager.StopMusic(0f);
        AudioManager.Play(Sfx.Encounter);
        for (int i = 0; i < 3; i++)
        {
            yield return ScreenFader.Instance.FadeOut(0f);
            yield return new WaitForSecondsRealtime(0.07f);
            yield return ScreenFader.Instance.FadeIn(0f);
            yield return new WaitForSecondsRealtime(0.07f);
        }
        yield return ScreenFader.Instance.FadeOut(0.2f);

        yield return SceneManager.LoadSceneAsync(BattleContext.BattleSceneName);
        yield return null;
        yield return ScreenFader.Instance.FadeIn();

        GameInput.Unlock(this);
        IsBusy = false;
    }

    /// <summary>Moves the player to another spawn point in the current scene, with a fade.</summary>
    public void Teleport(PlayerController player, string spawnId)
    {
        if (IsBusy) return;
        StartCoroutine(TeleportRoutine(player, spawnId));
    }

    private IEnumerator LoadRoutine(string sceneName, string spawnId)
    {
        IsBusy = true;
        GameInput.Lock(this);

        yield return ScreenFader.Instance.FadeOut();

        PendingSpawnId = spawnId;
        yield return SceneManager.LoadSceneAsync(sceneName);
        yield return null; // let Awake/Start of the new scene run (player placement, camera snap)

        yield return ScreenFader.Instance.FadeIn();

        GameInput.Unlock(this);
        IsBusy = false;
    }

    private IEnumerator TeleportRoutine(PlayerController player, string spawnId)
    {
        IsBusy = true;
        GameInput.Lock(this);

        yield return ScreenFader.Instance.FadeOut();

        var spawn = SpawnPoint.Find(spawnId);
        if (spawn != null)
        {
            player.PlaceAt(spawn);
            yield return new WaitForFixedUpdate(); // let room triggers register the new position
            CameraFollow.Main?.SnapToTarget();
        }
        else
        {
            Debug.LogWarning($"[SceneLoader] Không có SpawnPoint '{spawnId}' trong scene hiện tại.");
        }

        yield return ScreenFader.Instance.FadeIn();

        GameInput.Unlock(this);
        IsBusy = false;
    }
}
