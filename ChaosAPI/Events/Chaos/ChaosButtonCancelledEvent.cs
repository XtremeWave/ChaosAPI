using ChaosAPI.Hud;

namespace ChaosAPI.Events.Chaos;

/// <summary>
/// Invoked when a <see cref="CustomActionButton"/> click is cancelled. Do not use for vanilla <see cref="AbilityButton"/>s.
/// </summary>
/// <typeparam name="T">The <see cref="CustomActionButton"/> type.</typeparam>
/// <param name="button">The <see cref="CustomActionButton"/> whose click was cancelled.</param>
public sealed class ChaosButtonCancelledEvent<T>(T button) : ChaosEvent
    where T : CustomActionButton
{
    /// <summary>
    /// Gets the <see cref="CustomActionButton"/> whose click was cancelled.
    /// </summary>
    public T Button => button;
}

/// <summary>
/// Invoked when a <see cref="CustomActionButton"/> click is cancelled. Do not use for vanilla <see cref="AbilityButton"/>s.
/// </summary>
/// <param name="button">The <see cref="CustomActionButton"/> whose click was cancelled.</param>
public sealed class ChaosButtonCancelledEvent(CustomActionButton button) : ChaosEvent
{
    /// <summary>
    /// Gets the <see cref="CustomActionButton"/> whose click was cancelled.
    /// </summary>
    public CustomActionButton Button => button;
}
