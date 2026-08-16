using System.ComponentModel.DataAnnotations;

namespace adLotfBuildMaker.Api.Features.Items.UpdateRune;

 public record UpdateRuneRequestDto(
      [Required][StringLength(50)] string Name
    , [Required][StringLength(1000)] string WeaponEffectText
    , [Required][StringLength(1000)] string ShieldEffectText
    , 
      [AllowedValues( 
        "strength_rune"
      , "dexterity_rune"
      , "radiance_rune"
      , "inferno_rune"
      )] string RuneShape

      // https://github.com/JamesNK/Newtonsoft.Json/issues/2509
      // [JsonConverter(typeof(JsonStringEnumConverter))]
      // RuneShapesEnum RuneShape
 );
