using ChaosAPI.PluginLoading;

namespace ChaosAPI.Events;

/// <summary>
/// Abstract class for Chaos Events that can be cancelled.
/// </summary>
[ChaosIgnore]
public abstract class ChaosCancelableEvent : ChaosEvent
{
    /// <summary>
    /// Gets a value indicating whether the event is cancelled.
    /// </summary>
    public bool IsCancelled { get; private set; }

    /// <summary>
    /// Cancels the event.
    /// </summary>
    public void Cancel()
    {
        IsCancelled = true;
    }

    /// <summary>
    /// Uncancels the event.
    /// </summary>
    public void UnCancel()
    {
        IsCancelled = false;
    }
}
