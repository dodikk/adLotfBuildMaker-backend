using System.ComponentModel.DataAnnotations;
using adLotfBuildMaker.Api.Models.Runes;

namespace adLotfBuildMaker.Api.Features.Items.UpdateRune;


 public record UpdateRuneRequestDto(
      [Required][StringLength(50)] string Name
    , [Required][StringLength(1000)] string WeaponEffectText
    , [Required][StringLength(1000)] string ShieldEffectText
    , RuneShapesEnum RuneShape
 );

public record UpdateRuneResponseDto(
      Guid Id
    , string Name
    , string WeaponEffectText
    , string ShieldEffectText
    , RuneShapesEnum RuneShape
 );
