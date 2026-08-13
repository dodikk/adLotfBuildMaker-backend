using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using adLotfBuildMaker.Api.Models.Runes;

namespace adLotfBuildMaker.Api.Features.Runes.GetRune;

public static class GetSingleRuneEndpoint
{
    // GET api/v1/runes/{id}
    public static void MapGetSingleRune(this IEndpointRouteBuilder mapGroup)
    {
        mapGroup.MapGet(
            "/{id}", 
            async (
                  Guid id
                , adLotfBuildMakerContext dbContext
            ) =>
            {
                var result = await dbContext.Runes.FindAsync(id);
                return result;
            }
        )
        .WithName(RuneEndpointNames.GetSingleRune)
        .Produces<RuneDetailsDto>();
    }
}
