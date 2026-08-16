using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using adLotfBuildMaker.Api.Models.Runes;
using Microsoft.EntityFrameworkCore;

namespace adLotfBuildMaker.Api.Features.Runes.GetRunes;

public static class GetMultipleRunesEndpoint
{
    // GET api/v1/runes?runeShape=radiance
    public static void MapGetMultipleRunes(this IEndpointRouteBuilder mapGroup)
    {
        mapGroup.MapGet(
            "/", 
            async (
                  adLotfBuildMakerContext dbContext
                , [AsParameters] GetRunesListRequestDto apiRequest
            ) =>
            {
                var dbQueryBuilder = new GetMultipleRunesPredicateBuilder(dbContext, apiRequest);
                var predicate = await dbQueryBuilder.BuildFilterPredicateAsync();

                var result = await dbContext.Runes
                .Where(predicate)
                .Select(dbRune => 
                    new RuneSummaryDto(
                           Id: dbRune.Id
                        ,  Name: dbRune.Name
                        ,  WeaponEffectText: dbRune.WeaponEffectText
                        ,  ShieldEffectText: dbRune.ShieldEffectText
                        ,  RuneShape: dbRune.RuneShape.ToApiString()
                    )
                )
                .AsNoTracking()
                .ToListAsync();

                return result;
            }
        )
        .Produces<List<RuneSummaryDto>>()
        .AddOpenApiOperationTransformer((operation, context, cancelToken) =>
        {
            // TODO: document enum appropriately, in a dedicated swagger field
            operation?.Description = RuneEndpointNames.RuneShapeEnumDescription;
            return Task.CompletedTask;
        });
    }
}