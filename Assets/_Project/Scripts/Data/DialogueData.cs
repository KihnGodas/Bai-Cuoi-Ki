using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A conversation: an ordered list of pages shown one by one in the dialogue box.
/// Text supports TextMeshPro rich text (e.g. &lt;color=yellow&gt;).
/// </summary>
[CreateAssetMenu(fileName = "DLG_New", menuName = "Final Gem/Dialogue")]
public class DialogueData : ScriptableObject
{
    [Serializable]
    public class Line
    {
        [Tooltip("Optional. Leave empty for signs / narration.")]
        public string speaker;
        [TextArea(2, 5)] public string text;
    }

    public List<Line> lines = new List<Line>();
}
