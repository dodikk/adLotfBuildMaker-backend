using System.ComponentModel.DataAnnotations;

namespace adLotfBuildMaker.Api.Features.Runes.CreateRune;

 public record CreateRuneRequestDto(
      [Required][StringLength(50  )] string Name
    , [Required][StringLength(1000)] string WeaponEffectText
    , [Required][StringLength(1000)] string ShieldEffectText
    , 
      [AllowedValues( 
        "strength_rune"
      , "dexterity_rune"
      , "radiance_rune"
      , "inferno_rune"
      )]
      string RuneShape
      //
      // TODO: display enum values in swagger
      // https://medium.com/@vosarat1995/enums-in-openapi-swagger-in-net-9-de8824b1b634
      // https://medium.com/@vosarat1995/making-your-openapi-swagger-docs-ui-awesome-in-net-9-67fbde6b71b5
      //
      // [RegularExpression("^(strength_rune|dexterity_rune|radiance_rune|inferno_rune)")]
 );

public record CreateRuneResponseDto(
      Guid   Id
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
