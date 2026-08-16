using System.ComponentModel.DataAnnotations;
using adLotfBuildMaker.Api.Models.Runes;

namespace adLotfBuildMaker.Api.Features.Runes.GetRunes;


public record GetRunesListRequestDto(
    // TODO: maybe RuneShape should be a list instead
      RuneShapesEnum? RuneShape
    , Guid? WeaponId
);

 public record RuneSummaryDto(
// same as RuneRuneDetailsDto but might change later
      Guid Id
    , string Name
    , string WeaponEffectText
    , string ShieldEffectText
    , [AllowedValues( 
        "strength_rune"
      , "dexterity_rune"
      , "radiance_rune"
      , "inferno_rune"
      )] string RuneShape
 );

 