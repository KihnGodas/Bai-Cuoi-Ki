using System.Collections.Generic;
using UnityEngine;

/// <summary>Something a puzzle signal can drive: doors, spike gates...</summary>
public interface ISignalReceiver
{
    /// <summary>Called once per source in Awake, so the receiver knows how many inputs it has.</summary>
    void Register(SignalSource source);

    void OnSignal(SignalSource source, bool on);
}

/// <summary>
/// Base of every puzzle input (floor switch, lamp pillar, relic pedestal). Drag the receivers'
/// GameObjects into <see cref="targets"/>; every <see cref="ISignalReceiver"/> on them is notified
/// when this source turns on / off.
/// </summary>
public abstract class SignalSource : MonoBehaviour
{
    [Tooltip("Objects with an ISignalReceiver (Door, spike gate...).")]
    [SerializeField] private List<GameObject> targets = new List<GameObject>();

    private readonly List<ISignalReceiver> receivers = new List<ISignalReceiver>();

    public bool IsOn { get; private set; }

    protected virtual void Awake()
    {
        foreach (var t in targets)
        {
            if (t == null) continue;
            foreach (var r in t.GetComponents<ISignalReceiver>())
            {
                receivers.Add(r);
                r.Register(this);
            }
        }
    }

    protected void SetOn(bool on)
    {
        if (on == IsOn) return;
        IsOn = on;
        foreach (var r in receivers) r.OnSignal(this, on);
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        foreach (var t in targets)
        {
            if (t != null) Gizmos.DrawLine(transform.position, t.transform.position);
        }
    }
}
