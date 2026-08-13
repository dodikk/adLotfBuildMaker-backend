using System.ComponentModel.DataAnnotations;
using adLotfBuildMaker.Api.Models.Runes;


namespace adLotfBuildMaker.Api.Features.Runes.CreateRune;

 public record CreateRuneRequestDto(
      [Required][StringLength(50)] string Name
    , [Required][StringLength(1000)] string WeaponEffectText
    , [Required][StringLength(1000)] string ShieldEffectText
    , [AllowedValues( 
        "strength_rune"
      , "dexterity_rune"
      , "radiance_rune"
      , "inferno_rune"
      )] string RuneShape
 );

public record CreateRuneResponseDto(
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
