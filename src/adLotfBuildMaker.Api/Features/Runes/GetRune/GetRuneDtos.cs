using System.ComponentModel.DataAnnotations;

namespace adLotfBuildMaker.Api.Features.Runes.GetRune;

 public record RuneDetailsDto(
      Guid Id
    , string Name
    , string WeaponEffectText
    , string ShieldEffectText
    , [AllowedValues( 
        "strength_rune"
      , "dexterity_rune"
      , "radiance_rune"
      , "inferno_rune"
      )] string  RuneShape
 );
