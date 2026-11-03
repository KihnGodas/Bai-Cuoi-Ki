using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor / development builds only: measures frame times to tell real hitches (slow frames,
/// garbage collections) from uneven frame pacing. Every 5 s with a hitch it logs one summary line
/// (logging every slow frame would itself cause hitches). F3 toggles an on-screen counter.
/// </summary>
public class FrameStats : MonoBehaviour
{
    private const float ReportInterval = 5f;
    private const float SpikeMs = 25f;

    private float windowTime, windowMaxMs;
    private int windowFrames, windowSpikes, windowGc;
    private int lastGcCount;
    private float overlayTimer;
    private TextMeshProUGUI overlay;

    private void Start()
    {
        lastGcCount = System.GC.CollectionCount(0);
        var canvas = UIFactory.CreateCanvas("FrameStatsCanvas", transform, 200);
        overlay = UIFactory.CreateText("Fps", canvas, new Vector2(4f, 2f), new Vector2(160f, 12f), 8f, Color.green);
        overlay.gameObject.SetActive(false);
    }

    private void Update()
    {
        float ms = Time.unscaledDeltaTime * 1000f;
        int gc = System.GC.CollectionCount(0);

        windowTime += Time.unscaledDeltaTime;
        windowFrames++;
        windowMaxMs = Mathf.Max(windowMaxMs, ms);
        if (ms > SpikeMs) windowSpikes++;
        windowGc += gc - lastGcCount;
        lastGcCount = gc;

        if (Keyboard.current != null && Keyboard.current.f3Key.wasPressedThisFrame)
        {
            overlay.gameObject.SetActive(!overlay.gameObject.activeSelf);
        }
        overlayTimer += Time.unscaledDeltaTime;
        if (overlay.gameObject.activeSelf && overlayTimer >= 0.5f)
        {
            overlayTimer = 0f;
            overlay.text = $"{1000f / Mathf.Max(ms, 0.01f):0} FPS  {ms:0.0} ms";
        }

        if (windowTime < ReportInterval) return;
        if (windowSpikes > 0)
        {
            float avg = windowTime * 1000f / windowFrames;
            Debug.Log($"[FrameStats] {SceneManager.GetActiveScene().name}: TB {avg:0.0} ms ({1000f / avg:0} FPS), " +
                      $"chậm nhất {windowMaxMs:0.0} ms, {windowSpikes} frame > {SpikeMs:0} ms, GC chạy {windowGc} lần");
        }
        windowTime = windowMaxMs = 0f;
        windowFrames = windowSpikes = windowGc = 0;
    }
}
