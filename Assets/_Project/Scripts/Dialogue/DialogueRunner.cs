using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays a <see cref="DialogueData"/> page by page and locks player input meanwhile.
/// Z: next page (once the page is fully typed). X: reveal the whole page immediately.
/// </summary>
public class DialogueRunner : MonoBehaviour
{
    public static DialogueRunner Instance { get; private set; }

    private DialogueBox box;
    private DialogueData scratch;
    private DialogueData current;
    private Action onFinished;
    private int index;
    private int startedFrame;

    public bool IsRunning => current != null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        box = gameObject.AddComponent<DialogueBox>();
        box.CharacterRevealed += () => AudioManager.Play(Sfx.Blip);
    }

    /// <summary>Plays text built at run time (item use, pickups, save point...).</summary>
    public void Play(IEnumerable<string> pages, Action finished = null)
    {
        if (IsRunning) return;
        if (scratch == null) scratch = ScriptableObject.CreateInstance<DialogueData>();
        scratch.lines.Clear();
        foreach (var page in pages) scratch.lines.Add(new DialogueData.Line { text = page });
        Play(scratch, finished);
    }

    public void Play(DialogueData dialogue, Action finished = null)
    {
        if (IsRunning || dialogue == null || dialogue.lines.Count == 0) return;

        current = dialogue;
        onFinished = finished;
        index = 0;
        startedFrame = Time.frameCount; // ignore the Z press that opened the dialogue
        GameInput.Lock(this);
        ShowCurrent();
    }

    private void Update()
    {
        if (!IsRunning || Time.frameCount == startedFrame) return;

        if (box.IsTyping)
        {
            if (GameInput.CancelPressed) box.RevealAll();
        }
        else if (GameInput.InteractPressed)
        {
            index++;
            if (index < current.lines.Count) ShowCurrent();
            else Finish();
        }
    }

    private void ShowCurrent()
    {
        var line = current.lines[index];
        box.Show(line.speaker, line.text);
    }

    private void Finish()
    {
        box.Hide();
        var callback = onFinished;
        current = null;
        onFinished = null;
        GameInput.Unlock(this);
        callback?.Invoke();
    }
}
