using System;
using System.Collections.Generic;
using ChaosAPI.Utilities;
using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace ChaosAPI.Roles.SubRoles;

/// <summary>
/// Holds the secondary role slot of a player. Every player can hold at most one secondary role.
/// </summary>
/// <param name="cppPtr">The pointer to the C++ object.</param>
[RegisterInIl2Cpp]
public class PlayerRoleSlots(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private readonly List<ISubRole> _toAdd = [];

    private bool _removeQueued;

    private PlayerControl _player = null!;

    /// <summary>
    /// Gets the secondary role currently held by the player, if any.
    /// </summary>
    [HideFromIl2Cpp]
    public ISubRole? SubRole { get; private set; }

    /// <summary>
    /// Gets the team of the player's main role, captured while roles were handed out.
    /// </summary>
    /// <remarks>
    /// Only meaningful when <see cref="MainTeamKnown"/> is <see langword="true"/>. Once the player dies
    /// <c>Data.Role</c> becomes a ghost role, so the team can no longer be derived reliably afterwards.
    /// </remarks>
    [HideFromIl2Cpp]
    public ModdedRoleTeams MainTeam { get; private set; } = ModdedRoleTeams.Crewmate;

    /// <summary>
    /// Gets a value indicating whether <see cref="MainTeam"/> reflects a real, assigned role.
    /// </summary>
    public bool MainTeamKnown { get; private set; }

    /// <summary>
    /// Gets the vanilla role id the player had when roles were handed out, or -1 when unknown.
    /// </summary>
    public int MainRoleId { get; private set; } = -1;

    /// <summary>
    /// Gets a value indicating whether the player holds, or is about to receive, a secondary role.
    /// </summary>
    [HideFromIl2Cpp]
    public bool HasSubRole => SubRole != null || _toAdd.Count > 0;

    /// <summary>
    /// Re-reads the player's main role team.
    /// </summary>
    /// <remarks>
    /// The component is attached in <c>PlayerControl.Start</c>, which runs long before
    /// <c>RoleManager.SelectRoles</c>. Capturing at attach time would therefore record a team for
    /// everyone, so this is called once roles have actually been handed out.
    /// </remarks>
    internal void CaptureMainRole()
    {
        var data = _player == null ? null : _player.Data;

        MainRoleId = data?.Role == null ? -1 : (int)data.RoleType;
        MainTeam = FactionUtils.GetMainTeamOrDefault(_player);

        // Called from the SelectRoles postfix only, where roles are guaranteed to exist. Using
        // "Data.Role != null" as the proof would wrongly report true during Awake.
        MainTeamKnown = true;
    }

    /// <summary>
    /// Queues a secondary role to be applied on the next frame update.
    /// </summary>
    /// <param name="subRole">The secondary role to grant.</param>
    /// <returns><see langword="false"/> when the player already has, or is about to get, one.</returns>
    internal bool QueueAdd(ISubRole subRole)
    {
        if (HasSubRole)
        {
            Error($"Player {_player?.PlayerId} already has secondary role {SubRole?.Name ?? _toAdd[0].Name}; " +
                  $"refusing to add {subRole.Name}. A player can only hold one secondary role.");
            return false;
        }

        _toAdd.Add(subRole);
        return true;
    }

    /// <summary>
    /// Queues the current secondary role to be removed on the next frame update.
    /// </summary>
    internal void QueueRemove()
    {
        _removeQueued = true;
    }

    private void Awake()
    {
        _player = GetComponent<PlayerControl>();
        if (_player == null)
        {
            Error("PlayerRoleSlots could not find PlayerControl on the same GameObject.");
            Destroy(this);
            return;
        }

        SubRoleExtensions.SubRoleComponents[_player] = this;

        // Roles have not been handed out yet, and Data.Role is already non-null at this point (it holds
        // the default crewmate role while spawning). Capturing here would record every impostor as a
        // crewmate and never correct itself, so MainTeamKnown stays false until RoleManager.SelectRoles
        // has run and CaptureMainRole is called explicitly.
    }

    private void Update()
    {
        // Every client applies its own copy of the assignment, but gameplay logic only runs locally.
        ApplyQueuedChanges();

        if (SubRole == null || !_player.AmOwner)
        {
            return;
        }

        try
        {
            SubRole.Update(_player);
        }
        catch (Exception e)
        {
            Error($"Error while updating secondary role {SubRole.Name}: {e}");
        }
    }

    private void OnDestroy()
    {
        SubRoleExtensions.SubRoleComponents.Remove(_player);
        ClearSubRole();
    }

    private void ApplyQueuedChanges()
    {
        if (_removeQueued)
        {
            _removeQueued = false;
            ClearSubRole();
        }

        while (_toAdd.Count > 0)
        {
            var next = _toAdd[0];
            _toAdd.RemoveAt(0);

            try
            {
                SubRole = next;
                next.OnAssign(_player);
            }
            catch (Exception e)
            {
                Error($"Error while assigning secondary role {next.Name}: {e}");
                SubRole = null;
            }
        }
    }

    private void ClearSubRole()
    {
        if (SubRole == null)
        {
            return;
        }

        var previous = SubRole;
        SubRole = null;

        try
        {
            previous.OnRemove(_player);
        }
        catch (Exception e)
        {
            Error($"Error while removing secondary role {previous.Name}: {e}");
        }
    }
}
