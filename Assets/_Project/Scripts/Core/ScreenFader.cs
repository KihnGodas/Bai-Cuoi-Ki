using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Full-screen black overlay used for scene / room transitions. Builds its own Canvas so it
/// needs no prefab. Uses unscaled time so it still works while the game is paused.
/// </summary>
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [SerializeField] private float defaultDuration = 0.25f;

    private CanvasGroup group;

    public bool IsOpaque => group.alpha >= 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        BuildOverlay();
    }

    public IEnumerator FadeOut(float duration = -1f) => FadeTo(1f, duration);

    public IEnumerator FadeIn(float duration = -1f) => FadeTo(0f, duration);

    private IEnumerator FadeTo(float target, float duration)
    {
        if (duration < 0f) duration = defaultDuration;
        group.blocksRaycasts = true;

        float start = group.alpha;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }
        group.alpha = target;
        group.blocksRaycasts = target > 0f;
    }

    private void BuildOverlay()
    {
        var canvasGo = new GameObject("FaderCanvas", typeof(Canvas), typeof(CanvasGroup));
        canvasGo.transform.SetParent(transform, false);

        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; // above every other UI, including the dialogue box

        group = canvasGo.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;

        var imageGo = new GameObject("Black", typeof(RectTransform), typeof(Image));
        imageGo.transform.SetParent(canvasGo.transform, false);
        var rt = (RectTransform)imageGo.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        imageGo.GetComponent<Image>().color = Color.black;
    }
}
