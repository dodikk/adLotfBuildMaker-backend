using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using adLotfBuildMaker.Api.Models.Runes;
using Microsoft.Extensions.Caching.Hybrid;

namespace adLotfBuildMaker.Api.Features.Runes.GetRune;

public static class GetSingleRuneEndpoint
{
    // GET api/v1/runes/{id}
    public static void MapGetSingleRune(this IEndpointRouteBuilder mapGroup)
    {
        mapGroup.MapGet(
            "/{id}", 
            async (
                  Guid                    id
                , adLotfBuildMakerContext dbContext
                , HybridCache             cache
            ) =>
            {
                // TODO: why getting http500 response?
                string cacheKey = string.Format(
                      RuneEndpointNames.CacheKeyFormatSingleRune
                    , id
                );
        
                return await cache.GetOrCreateAsync(
                      cacheKey
                    , factory: async cacheOpCancelToken =>
                    {
        
                        var dbRune = await dbContext.Runes.FindAsync(id);
                        if (dbRune is null)
                        {
                            return null;
                        }
        
                        var result = new RuneDetailsDto(
                              Id              : dbRune.Id
                            , Name            : dbRune.Name
                            , WeaponEffectText: dbRune.WeaponEffectText
                            , ShieldEffectText: dbRune.ShieldEffectText
                            , RuneShape       : dbRune.RuneShape.ToApiString()
                        );
        
                        return result;
                    }
                    , tags: [RuneEndpointNames.CacheTagRuneApi]
                );
            }
        )

        // mapGroup.MapGet(
        //     "/{id}", 
        //     async (
        //           Guid                    id
        //         , adLotfBuildMakerContext dbContext
        //         , HybridCache             cache
        //     ) =>
        //     {
        //         var dbRune = await dbContext.Runes.FindAsync(id);
        //         if (dbRune is null)
        //         {
        //             return Results.NotFound();
        //         }
        //
        //         var result = new RuneDetailsDto(
        //                 Id              : dbRune.Id
        //             , Name            : dbRune.Name
        //             , WeaponEffectText: dbRune.WeaponEffectText
        //             , ShieldEffectText: dbRune.ShieldEffectText
        //             , RuneShape       : dbRune.RuneShape.ToApiString()
        //         );
        //
        //         return Results.Ok(result);
        //     }
        // )
        .WithName(RuneEndpointNames.GetSingleRune)
        .Produces<RuneDetailsDto>()
        .Produces(StatusCodes.Status404NotFound)
        .AddOpenApiOperationTransformer((operation, context, cancelToken) =>
        {
            // TODO: document enum appropriately, in a dedicated swagger field
            operation?.Description = RuneEndpointNames.RuneShapeEnumDescription;
            return Task.CompletedTask;
        })
        .WithRequestTimeout(policyName: "api-read");
    }
}
