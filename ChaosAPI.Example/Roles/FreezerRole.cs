using ChaosAPI.Roles;
using ChaosAPI.Utilities.Assets;
using UnityEngine;

namespace ChaosAPI.Example.Roles;

public class FreezerRole : ImpostorRole, ICustomRole
{
    public string IdPart => "Freezer";
    public string IdPrefix => "ApiExample.Role.Impostor";
    public Color RoleColor => Palette.Blue;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = ChaosAssets.ImpostorFile,
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(ChaosAssets.ImpostorFile.LoadAsset(), "ApiExample.Role.Impostor.Freezer"),
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 2,
    };
}
