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
    private static void ResetStatics() => PendingSpawnId = SpawnPoint.DefaultId;

    public void LoadScene(string sceneName, string spawnId = null)
    {
        if (IsBusy) return;
        StartCoroutine(LoadRoutine(sceneName, string.IsNullOrEmpty(spawnId) ? SpawnPoint.DefaultId : spawnId));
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
