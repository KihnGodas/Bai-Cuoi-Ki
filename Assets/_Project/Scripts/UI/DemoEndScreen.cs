using TMPro;
using UnityEngine;

/// <summary>
/// "Hết demo" screen (scene Demo_End): what the player chose for the Ruins guardian, final stats
/// and play time. Z goes back to <see cref="nextScene"/> (Boot continues from the save at the gate).
/// </summary>
public class DemoEndScreen : MonoBehaviour
{
    [SerializeField] private string bossEncounterId = "L10_Guardian";
    [SerializeField] private string nextScene = "Boot";

    private TextMeshProUGUI hint;
    private float readyAt; // Z works once everything is on screen
    private bool done;

    private void Start()
    {
        GameInput.Lock(this);

        var canvas = UIFactory.CreateCanvas("DemoEndCanvas", transform, 50);
        UIFactory.CreateImage("Background", canvas, Vector2.zero, new Vector2(320f, 240f), Color.black);
        var root = UIFactory.CreateCentered("Content", canvas, new Vector2(320f, 240f));

        var title = UIFactory.CreateText("Title", root, new Vector2(0f, 40f), new Vector2(320f, 40f), UIFactory.HugeText, Color.white, TextAlignmentOptions.Top);
        title.text = "HẾT DEMO";

        var outcome = GameState.GetOutcome(bossEncounterId);
        string choice = outcome == EncounterOutcome.Spared
            ? "Bạn đã tha thứ cho Kẻ Canh Giữ Đống Tro Tàn."
            : outcome == EncounterOutcome.Killed
                ? "<color=#ff6060>Bạn đã tiêu diệt Kẻ Canh Giữ Đống Tro Tàn.</color>"
                : "";
        var p = GameState.Player;
        var summary = UIFactory.CreateText("Summary", root, new Vector2(30f, 85f), new Vector2(260f, 100f), UIFactory.BodyText, Color.white, TextAlignmentOptions.Top);
        summary.text = $"{choice}\n\nLV {p.level}   EXP {p.exp}   Vàng {p.gold}\nThời gian chơi {GameState.FormatPlayTime(GameState.PlayTime)}\n\n"
                + "<color=#ffff40>Thế giới đã bắt đầu ghi nhớ lựa chọn của bạn...</color>";

        hint = UIFactory.CreateText("Hint", root, new Vector2(0f, 200f), new Vector2(320f, 20f), UIFactory.SmallText, UIFactory.Gray, TextAlignmentOptions.Top);
        hint.text = "Cảm ơn bạn đã chơi!  [Z]";

        // Slow reveal: title, then the summary, then the hint.
        UIPanelAnim.Add(title.rectTransform, UIPanelAnim.Style.Drop, 0.7f, 40f).Show(0.3f);
        UIPanelAnim.Add(summary.rectTransform, UIPanelAnim.Style.Fade, 0.8f).Show(1.1f);
        UIPanelAnim.Add(hint.rectTransform, UIPanelAnim.Style.Fade, 0.5f).Show(2.2f);
        readyAt = Time.unscaledTime + 2.2f;
    }

    private void Update()
    {
        if (done) return;
        if (Time.unscaledTime >= readyAt)
        {
            var c = hint.color;
            c.a = 0.55f + 0.45f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3f));
            hint.color = c;
        }
        if (!GameInput.InteractPressed || Time.unscaledTime < readyAt) return;
        if (SceneLoader.Instance == null || SceneLoader.Instance.IsBusy) return;
        done = true;
        GameInput.Unlock(this);
        SceneLoader.Instance.LoadScene(nextScene);
    }
}
