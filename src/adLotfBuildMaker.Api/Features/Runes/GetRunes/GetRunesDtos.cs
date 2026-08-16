using System.ComponentModel.DataAnnotations;

namespace adLotfBuildMaker.Api.Features.Runes.GetRunes;


public record GetRunesListRequestDto(
      // TODO: 1. maybe RuneShape should be a list instead
      // TODO: 2. why does swagger crash with AllowedValues but works with string?
      // TODO: 3. why does AllowedValues crash here but works for CreateRuneRequestDto?
      //
      // [AllowedValues( 
      //   "strength_rune"
      // , "dexterity_rune"
      // , "radiance_rune"
      // , "inferno_rune"
      // )] 
      // ---
      // [RegularExpression("^(strength_rune|dexterity_rune|radiance_rune|inferno_rune)")]
      string? RuneShape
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

 