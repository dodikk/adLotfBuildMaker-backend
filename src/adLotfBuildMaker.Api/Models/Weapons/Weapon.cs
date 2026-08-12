namespace adLotfBuildMaker.Api.Models.Weapons;

public class Weapon
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    // public required string ImageId { get; set; }
    // public required string ThumbnailImageId { get; set; }

    public WeaponTraitsEnum WeaponTrait { get; set; }
    public WeaponCategoriesEnum WeaponCategory { get; set; }

    // TODO: add damage and attribute scaling fields. 
    // Might be a separate table since that value changes over time

    public int RequiredStrength { get; set; }
    public int RequiredDexterity { get; set; }
    public int RequiredRadiance { get; set; }
    public int RequiredInferno { get; set; }
}
