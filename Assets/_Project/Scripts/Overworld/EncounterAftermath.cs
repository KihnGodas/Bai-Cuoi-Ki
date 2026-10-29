using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What happens in the overworld once an encounter is over (the player is put back in this scene
/// after the battle): one time, it plays the spared / killed lines and gives the matching items
/// (L8: Hiệp Sĩ Mù hands over a Bánh Quy Cổ Đại; L10: the guardian's farewell or last words).
/// Every time the scene loads, <see cref="activateWhenResolved"/> is on only if the encounter is
/// resolved (e.g. the gate to Snow).
/// </summary>
public class EncounterAftermath : MonoBehaviour
{
    [Tooltip("Same id as the EncounterTrigger's encounter.")]
    [SerializeField] private string encounterId;
    [TextArea(2, 4)] [SerializeField] private List<string> sparedLines = new List<string>();
    [SerializeField] private List<ItemData> sparedItems = new List<ItemData>();
    [TextArea(2, 4)] [SerializeField] private List<string> killedLines = new List<string>();
    [SerializeField] private List<ItemData> killedItems = new List<ItemData>();
    [SerializeField] private List<GameObject> activateWhenResolved = new List<GameObject>();

    private string DoneFlag => encounterId + "_aftermath";

    private IEnumerator Start()
    {
        var outcome = GameState.GetOutcome(encounterId);
        foreach (var go in activateWhenResolved)
        {
            if (go != null) go.SetActive(outcome != EncounterOutcome.None);
        }
        if (outcome == EncounterOutcome.None || GameState.HasFlag(DoneFlag)) yield break;

        while (SceneLoader.Instance != null && SceneLoader.Instance.IsBusy) yield return null;
        GameState.SetFlag(DoneFlag);

        bool spared = outcome == EncounterOutcome.Spared;
        var pages = new List<string>(spared ? sparedLines : killedLines);
        foreach (var item in spared ? sparedItems : killedItems)
        {
            if (item == null) continue;
            pages.Add(GameState.Inventory.Add(item)
                ? $"* Bạn nhận được {item.displayName}."
                : $"* Túi đồ đã đầy...\n* Bạn đành bỏ lại {item.displayName}.");
        }
        if (pages.Count > 0) DialogueRunner.Instance.Play(pages);
    }
}
