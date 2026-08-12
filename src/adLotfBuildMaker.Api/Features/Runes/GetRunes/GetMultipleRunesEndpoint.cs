using adLotfBuildMaker.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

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
                var result = await dbContext.Runes
                .Where(dbRune => 
                       apiRequest.RuneShape == null
                    || dbRune.RuneShape == apiRequest.RuneShape! 
                )
                .Select(dbRune => new RuneSummaryDto(
                       Id: dbRune.Id
                    ,  Name: dbRune.Name
                    ,  WeaponEffectText: dbRune.WeaponEffectText
                    ,  ShieldEffectText: dbRune.ShieldEffectText
                    ,  RuneShape: dbRune.RuneShape
                ))
                .AsNoTracking()
                .ToListAsync();

                return result;
            }
        )
        .Produces<List<RuneSummaryDto>>();
    }
}