namespace MiraAPI.Roles.Neutral;

/// <summary>
/// The win conditions a neutral role can use without writing its own game-over logic.
/// </summary>
/// <remarks>
/// These cover the two shapes almost every neutral role falls into.
/// Anything more specific needs its own check and should leave this at <see cref="Never"/> and handle the game-over event itself.
/// </remarks>
public enum NeutralWinCondition
{
    /// <summary>
    /// The neutral role never wins on its own. Use this when the role implements a custom condition.
    /// </summary>
    Never = 0,

    /// <summary>
    /// The role wins if its holder is still alive when the game ends, no matter which side won.
    /// </summary>
    Survive = 1,

    /// <summary>
    /// The role wins if its holder is alive and no crewmate or impostor is left alive.
    /// </summary>
    /// <remarks>
    /// Other neutral players do not block this: two killing neutrals alive at the same time both win,
    /// which matches how these roles are normally scored.
    /// </remarks>
    LastStanding = 2,
}
