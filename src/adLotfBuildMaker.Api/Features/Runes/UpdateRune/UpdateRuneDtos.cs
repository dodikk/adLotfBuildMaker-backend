using System.ComponentModel.DataAnnotations;
using adLotfBuildMaker.Api.Models.Runes;

namespace adLotfBuildMaker.Api.Features.Items.UpdateRune;


 public record UpdateRuneRequestDto(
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
