namespace ChaosAPI.Networking.SubRoles;

/// <summary>
/// Payload identifying a secondary role by its network id.
/// </summary>
/// <param name="Id">The id in the form <c>pluginGuid:typeFullName</c>.</param>
public record struct SubRoleData(string Id);
