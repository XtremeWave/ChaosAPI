namespace ChaosAPI.Events.Vanilla.Gameplay;

/// <summary>
/// The event that is invoked when the intro cutscene is shown. Non-cancelable.
/// </summary>
/// <param name="introCutscene">The intro cutscene.</param>
public class IntroBeginEvent(IntroCutscene introCutscene) : ChaosEvent
{
    /// <summary>
    /// Gets the <see cref="global::IntroCutscene"/> instance.
    /// </summary>
    public IntroCutscene IntroCutscene => introCutscene;
}
