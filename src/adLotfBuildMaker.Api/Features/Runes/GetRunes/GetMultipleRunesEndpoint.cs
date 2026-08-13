using adLotfBuildMaker.Api.Data;
using Microsoft.EntityFrameworkCore;
using adLotfBuildMaker.Api.Models.Runes;

namespace adLotfBuildMaker.Api.Features.Runes.GetRunes;

public static class GetMultipleRunesEndpoint
{
    private static bool RuneShapePredicate(Rune dbRune, GetRunesListRequestDto query)
    {
        bool result = 
               query.RuneShape == null
            || dbRune.RuneShape == query.RuneShape! ;

        return result;
    }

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
                var result = await dbContext.Runes
                .Where(
                    dbRune => RuneShapePredicate(dbRune, apiRequest)
                )
                .Select(dbRune => 
                    new RuneSummaryDto(
                           Id: dbRune.Id
                        ,  Name: dbRune.Name
                        ,  WeaponEffectText: dbRune.WeaponEffectText
                        ,  ShieldEffectText: dbRune.ShieldEffectText
                        ,  RuneShape: dbRune.RuneShape
                    )
                )
                .AsNoTracking()
                .ToListAsync();

                return result;
            }
        )
        .Produces<List<RuneSummaryDto>>();
    }
}