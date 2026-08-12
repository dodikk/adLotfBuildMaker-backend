namespace adLotfBuildMaker.Api.Models.Runes;

public class Rune
{
    public Guid Id { get; set; }

    // TODO: is separate table for this enum needed?
    //       seems like EntityFramework is capable enough on its own
    // https://learn.microsoft.com/en-us/ef/ef6/modeling/code-first/data-types/enums
    // 
    // public RuneShape? RuneShape { get; set; }
    // public /*reauired*/ Guid RuneShapeId { get; set; }
    public RuneShapesEnum RuneShape { get; set; }

    public required string Name { get; set; }
    public required string WeaponEffectText { get; set; }
    public required string ShieldEffectText { get; set; }
}
