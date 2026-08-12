using adLotfBuildMaker.Api.Models.Runes;

namespace adLotfBuildMaker.Api.Features.Runes.GetRune;

 public record RuneDetailsDto(
      Guid Id
    , string Name
    , string WeaponEffectText
    , string ShieldEffectText
    , RuneShapesEnum RuneShape
 );
 