using System.ComponentModel.DataAnnotations;

namespace adLotfBuildMaker.Api.Features.Runes.DeleteRune;

public record DeleteMultipleRunesDto(
    Guid[] RuneIdsMultiple
);
