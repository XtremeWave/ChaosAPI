namespace ChaosAPI.Networking;

/// <summary>
/// Chaos RPCs.
/// </summary>
/// <remarks>
/// Append only. Values are implicit: inserting a member in the middle shifts every later id, and a
/// mismatched id is not an error at runtime — it silently runs the wrong handler on clients that have a
/// different build, which only shows up online, never in single player.
/// </remarks>
public enum ChaosRpc : uint
{
    /// <summary>
    /// Syncs the game options.
    /// </summary>
    SyncGameOptions,

    /// <summary>
    /// Syncs the role options.
    /// </summary>
    SyncRoleOptions,

    /// <summary>
    /// Adds a modifier to a player.
    /// </summary>
    AddModifier,

    /// <summary>
    /// Removes a modifier from a player.
    /// </summary>
    RemoveModifier,

    /// <summary>
    /// Syncs all modifiers at once.
    /// </summary>
    SyncModifiers,

    /// <summary>
    /// Custom Murder RPC.
    /// </summary>
    CustomMurder,

    /// <summary>
    /// Custom Murder RPC Confirmation.
    /// </summary>
    ConfirmCustomMurder,

    /// <summary>
    /// Advanced Custom Murder RPC.
    /// </summary>
    AdvancedCustomMurder,

    /// <summary>
    /// Advanced Custom Murder RPC Confirmation.
    /// </summary>
    ConfirmAdvancedCustomMurder,

    /// <summary>
    /// Framed Custom Murder RPC.
    /// </summary>
    FramedCustomMurder,

    /// <summary>
    /// Framed Custom Murder RPC Confirmation.
    /// </summary>
    ConfirmFramedCustomMurder,

    /// <summary>
    /// Custom Game Over RPC.
    /// </summary>
    CustomGameOver,

    /// <summary>
    /// Custom RPC to undo a player's vote.
    /// </summary>
    RemoveVote,

    /// <summary>
    /// Custom RPC to replace Among Us CastVote.
    /// </summary>
    CastVote,

    /// <summary>
    /// Custom RPC to replace Among Us QueueOverruleVotes.
    /// </summary>
    QueueOverruleVotes,

    /// <summary>
    /// Custom RPC to sync the Gamemode option.
    /// </summary>
    SyncGamemodeOption,
    /// <summary>
    /// Adds a secondary role to a player.
    /// </summary>
    AddSubRole,

    /// <summary>
    /// Removes a secondary role from a player.
    /// </summary>
    RemoveSubRole,
}
