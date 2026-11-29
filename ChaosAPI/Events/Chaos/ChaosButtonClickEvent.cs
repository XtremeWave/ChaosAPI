using ChaosAPI.Hud;

namespace ChaosAPI.Events.Chaos;

/// <summary>
/// Button click event for <see cref="CustomActionButton"/>s only. Do not use for vanilla <see cref="AbilityButton"/>s.
/// </summary>
/// <typeparam name="T">The <see cref="CustomActionButton"/> type.</typeparam>
/// <param name="button">The <see cref="CustomActionButton"/> that was clicked.</param>
/// <param name="genericClickEvent">The generic <see cref="ChaosButtonClickEvent"/> invoked before button-specific events.</param>
public class ChaosButtonClickEvent<T>(T button, ChaosButtonClickEvent genericClickEvent) : ChaosCancelableEvent
    where T : CustomActionButton
{
    /// <summary>
    /// Gets the <see cref="CustomActionButton"/> that was clicked.
    /// </summary>
    public T Button => button;

    /// <summary>
    /// Gets the generic <see cref="ChaosButtonClickEvent"/> that is invoked before this button-specific event.
    /// </summary>
    public ChaosButtonClickEvent GenericClickEvent => genericClickEvent;
}

/// <summary>
/// Button click event for <see cref="CustomActionButton"/>s only. Do not use for vanilla <see cref="AbilityButton"/>s.
/// </summary>
/// <param name="button">The <see cref="CustomActionButton"/> that was clicked.</param>
public class ChaosButtonClickEvent(CustomActionButton button) : ChaosCancelableEvent
{
    /// <summary>
    /// Gets the <see cref="CustomActionButton"/> that was clicked.
    /// </summary>
    public CustomActionButton Button => button;
}
