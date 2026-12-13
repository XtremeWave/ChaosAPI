using System;
using Il2CppSystem.Text;
using MiraAPI.Patches.Stubs;
using MiraAPI.Translation;
using UnityEngine;

namespace MiraAPI.Roles.Neutral;

/// <summary>
/// Base class for neutral roles.
/// </summary>
/// <param name="cppPtr">The IL2CPP pointer handed to <see cref="RoleBehaviour"/>.</param>
/// <remarks>
/// Neutral roles do not take a side in the crewmate/impostor conflict: they are registered with
/// <see cref="ModdedRoleTeams.Custom"/> and win or lose through their own condition. This base handles the
/// parts every neutral role needs the same way — no task list, an explanatory task header, and no comms
/// or sabotage visibility. A derived role only has to declare its
/// <see cref="ICustomRole.RoleOptionsGroup"/> and its win condition.
/// </remarks>
public abstract class NeutralRole(IntPtr cppPtr) : RoleBehaviour(cppPtr), INeutralWinCondition
{
    /// <summary>
    /// Gets the win condition used when the game ends, or <see cref="NeutralWinCondition.Never"/> when the
    /// role handles winning itself.
    /// </summary>
    protected virtual NeutralWinCondition WinCondition => NeutralWinCondition.Never;

    /// <summary>
    /// Gets the locale key of the header shown in the task list, explaining that the player has no tasks.
    /// </summary>
    protected virtual string TaskHeaderLocale => "MiraApi.RoleTeam.Neutral.TaskHeader";

    /// <summary>
    /// Gets the colour used for the task header text.
    /// </summary>
    /// <remarks>
    /// A neutral role is not required to implement <see cref="ICustomRole"/>, so the role colour is not
    /// available here; override this to match the role's own colour.
    /// </remarks>
    protected virtual Color HeaderColor => Color.gray;

    /// <inheritdoc />
    public override bool IsDead => false;

    /// <inheritdoc />
    public override bool IsAffectedByComms => false;

    /// <inheritdoc />
    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        if (!playerControl.AmOwner)
        {
            return;
        }

        var task = PlayerTask.GetOrCreateTask<ImportantTextTask>(playerControl, 0);
        task.Text = $"{HeaderColor.ToTextColor()}{MiraLocaleManager.Get(TaskHeaderLocale)}</color>";
        task.name = "NeutralRoleText";
    }

    /// <inheritdoc />
    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);

        if (!targetPlayer.AmOwner)
        {
            return;
        }

        PlayerTask? header = null;
        foreach (var playerTask in targetPlayer.myTasks)
        {
            if (playerTask.name == "NeutralRoleText")
            {
                header = playerTask;
                break;
            }
        }

        if (header != null)
        {
            targetPlayer.myTasks.Remove(header);
            UnityEngine.Object.Destroy(header.gameObject);
        }
    }

    /// <inheritdoc />
    public override bool CanUse(IUsable console)
    {
        return GameManager.Instance.LogicUsables.CanUse(console, Player);
    }

    /// <inheritdoc />
    public override void AppendTaskHint(StringBuilder taskStringBuilder)
    {
        // Neutral roles have no tasks, so the vanilla "x/y tasks" hint must stay empty.
    }

    /// <inheritdoc />
    public bool? TryDecideWin(GameOverReason reason)
    {
        return WinCondition switch
        {
            NeutralWinCondition.Survive => IsHolderAlive,
            NeutralWinCondition.LastStanding => IsHolderAlive && NoOtherTeamStanding(),
            _ => null,
        };
    }

    private bool IsHolderAlive => Player && Player.Data != null && !Player.Data.IsDead;

    /// <summary>
    /// Returns whether every living player other than neutral roles is gone.
    /// </summary>
    /// <remarks>
    /// Other neutrals are skipped on purpose: two killing neutrals alive at the same time both satisfy
    /// their condition, which is how these roles are normally scored.
    /// </remarks>
    private static bool NoOtherTeamStanding()
    {
        if (GameData.Instance == null)
        {
            return false;
        }

        foreach (var info in GameData.Instance.AllPlayers)
        {
            if (!info || info.IsDead || info.Object == null)
            {
                continue;
            }

            if (info.Role is NeutralRole)
            {
                continue;
            }

            return false;
        }

        return true;
    }
}
