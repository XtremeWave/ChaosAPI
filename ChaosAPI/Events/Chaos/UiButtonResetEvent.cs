namespace ChaosAPI.Events.Chaos;

/// <summary>
/// Event fired by Chaos API prior to adjusting the UI buttons at the top right of the screen.
/// </summary>
public class UiButtonResetEvent : ChaosEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UiButtonResetEvent"/> class.
    /// </summary>
    public UiButtonResetEvent()
    {
        // nothing!
    }
}
