namespace adLotfBuildMaker.Api.Models.GameBuilds;

using adLotfBuildMaker.Api.Models.Spells;

public class EquippedSpell
{
    public Guid Id { get; set; }

    public Guid BuildId { get; set; }
    public Build? Build { get; set; }

    public Guid SpellId { get; set; }
    public Spell? Spell { get; set; }
}