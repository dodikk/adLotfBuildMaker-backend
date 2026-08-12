namespace adLotfBuildMaker.Api.Models.WeaponScaling;

using adLotfBuildMaker.Api.Models.Weapons;

// one to many relation.
// same WeaponId might belong to multiple categories 
// some quality weapons might be treated as low tier "pure str" or "pure dex" 
// 
public class WeaponScalingCategory
{
    public Guid Id { get; set; }

    public Guid WeaponId { get; set; }
    public Weapon? Weapon { get; set; }

    public WeaponScalingCategoriesEnum ScalingCategoryValue { get; set; }
}
