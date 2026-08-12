namespace adLotfBuildMaker.Api.Models.Spells;

public class Spell
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; } 

    // == normal spells
    public int RequiredRadiance { get; set; }
    public int RequiredInferno { get; set; }

    // == arrows or throwables
    public int RequiredStrength { get; set; }
    public int RequiredDexterity { get; set; }
}