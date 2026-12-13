namespace MiraAPI.Roles.Neutral;

/// <summary>
/// Implemented by roles that decide their own win at the end of the game.
/// </summary>
/// <remarks>
/// <see cref="RoleBehaviour.DidWin"/> is consulted once per player when the game ends, which makes it the
/// only place that can change the winner list. A role implementing this takes over that call; every other
/// role keeps the vanilla behaviour untouched.
/// </remarks>
public interface INeutralWinCondition
{
    /// <summary>
    /// Decides whether this role's holder won.
    /// </summary>
    /// <param name="reason">Why the game ended.</param>
    /// <returns>
    /// <see langword="true"/> or <see langword="false"/> to override the vanilla result, or
    /// <see langword="null"/> to let the vanilla logic decide.
    /// </returns>
    bool? TryDecideWin(GameOverReason reason);
}
