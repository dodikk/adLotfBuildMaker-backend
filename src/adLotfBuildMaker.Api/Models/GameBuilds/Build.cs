namespace adLotfBuildMaker.Api.Models.GameBuilds;

public class Build
{
    public Guid Id { get; set; }

    public required string Name { get; set; }
    public required string Description { get; set; }


    // TODO: foreign key to keycloak
    // public required string AuthorId { get; set; }

    // === Stats
    public int StatsStrength { get; set; }
    public int StatsDexterity { get; set; }
    public int StatsRadiance { get; set; }
    public int StatsInferno { get; set; }
    public int StatsLife { get; set; }
    public int StatsStamina { get; set; }

    // === Weapons
    public Guid? PrimaryWeaponId { get; set; }
    public Guid? OffhandWeaponId { get; set; }
    public Guid? RangeddWeaponId { get; set; }


    // === Rings
    public Guid? FirstRingId { get; set; }
    public Guid? SecondRingId { get; set; }
    public Guid? NecklaceId { get; set; }


    // === Armor
    public Guid? HeadArmorId { get; set; }
    public Guid? BodyArmorId { get; set; }
    public Guid? HandsArmorId { get; set; }
    public Guid? LegsArmorId { get; set; }
}
