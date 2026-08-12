namespace adLotfBuildMaker.Api.Models.WeaponSocketing;

using adLotfBuildMaker.Api.Models.Runes;
using adLotfBuildMaker.Api.Models.Weapons;

public class WeaponSocketSlot
{
    public Guid Id { get; set; }
    public RuneSlotsEnum RuneSlot { get; set; }
    
    public Guid WeaponId { get; set; }
    public Weapon? Weapon { get; set; }

    public int UnlockOrder { get; set; }
}