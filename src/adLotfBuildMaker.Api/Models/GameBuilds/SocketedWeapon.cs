namespace adLotfBuildMaker.Api.Models.GameBuilds;

using adLotfBuildMaker.Api.Models.Weapons;
using adLotfBuildMaker.Api.Models.Runes;

public class SocketedWeapon
{
    public Guid Id { get; set; }

    public Guid BuildId { get; set; }
    public Build? Build { get; set; }

    public Guid WeaponId { get; set; }
    public Weapon? Weapon { get; set; }
    public bool IsOffhandWeapon { get; set; }

    public Guid RuneId { get; set; }
    public Rune? Rune { get; set; }
}