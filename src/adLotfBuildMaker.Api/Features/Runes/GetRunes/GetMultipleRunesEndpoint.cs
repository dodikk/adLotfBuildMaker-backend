using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using adLotfBuildMaker.Api.Models.Runes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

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
                ,                HybridCache             cache
                , [AsParameters] GetRunesListRequestDto  apiRequest
            ) =>
            {
                bool isAllDatasetRequested = 
                       string.IsNullOrWhiteSpace(apiRequest.RuneShape) 
                    && (apiRequest.WeaponId == null);

                string cacheKey = 
                    isAllDatasetRequested 
                        ? RuneEndpointNames.CacheKeyAllRunes
                        : string.Format(
                              //
                              // TODO: how to invalidate all key combinations?
                              //
                              RuneEndpointNames.CacheKeyFormatRuneListSearch
                            , apiRequest.RuneShape
                            , apiRequest.WeaponId
                        ); 

                return await cache.GetOrCreateAsync(
                      cacheKey
                    , factory: async cacheOpCancelToken =>
                    {
                        var dbQueryBuilder = new GetMultipleRunesPredicateBuilder(dbContext, apiRequest);
                        var predicate = await dbQueryBuilder.BuildFilterPredicateAsync();

                        var result = await dbContext.Runes
                        .Where(predicate)
                        .Select(dbRune => 
                            new RuneSummaryDto(
                                   Id              : dbRune.Id
                                ,  Name            : dbRune.Name
                                ,  WeaponEffectText: dbRune.WeaponEffectText
                                ,  ShieldEffectText: dbRune.ShieldEffectText
                                ,  RuneShape       : dbRune.RuneShape.ToApiString()
                            )
                        )
                        .AsNoTracking()
                        .ToListAsync(cacheOpCancelToken);

                        return result;
                    },
                    tags: [
                          RuneEndpointNames.CacheTagRuneList
                        , RuneEndpointNames.CacheTagRuneApi
                    ]);
            }
        )
        .Produces<List<RuneSummaryDto>>()
        .AddOpenApiOperationTransformer((operation, context, cancelToken) =>
        {
            // TODO: document enum appropriately, in a dedicated swagger field
            operation?.Description = RuneEndpointNames.RuneShapeEnumDescription;
            return Task.CompletedTask;
        })
        .WithRequestTimeout(policyName: "api-read");
    }
}