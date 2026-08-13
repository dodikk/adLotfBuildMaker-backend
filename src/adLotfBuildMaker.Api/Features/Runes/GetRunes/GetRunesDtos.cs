using adLotfBuildMaker.Api.Models.Runes;

namespace adLotfBuildMaker.Api.Features.Runes.GetRunes;


public record GetRunesListRequestDto(
    // TODO: maybe this should be a list
      RuneShapesEnum? RuneShape
    , Guid? WeaponId
);

 public record RuneSummaryDto(
// same as RuneRuneDetailsDto but might change later
      Guid Id
    , string Name
    , string WeaponEffectText
    , string ShieldEffectText
    , RuneShapesEnum RuneShape
 );

 