using System;

namespace ChaosAPI.Events;

/// <summary>
/// Wrapper for <see cref="ChaosEvent"/> handlers.
/// </summary>
/// <param name="eventHandler">The action for the event handler.</param>
/// <param name="priority">The priority of the handler.</param>
[Obsolete("Use ChaosEventHandle instead. This will be removed in a future version.")]
public class ChaosEventWrapper(Delegate eventHandler, int priority)
{
    /// <summary>
    /// Gets the event handler delegate.
    /// </summary>
    public Delegate EventHandler => eventHandler;

    /// <summary>
    /// Gets the priority of the handler. Lower values are called first.
    /// </summary>
    public int Priority => priority;
}
