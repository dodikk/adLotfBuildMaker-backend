using System.Security.Claims;
using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using adLotfBuildMaker.Api.Models.Runes;
using Microsoft.Extensions.Caching.Hybrid;

namespace adLotfBuildMaker.Api.Features.Runes.CreateRune;


public static class GetSingleRuneEndpoint
{
    // POST api/v1/runes
    public static void MapCreateSingleRune(this IEndpointRouteBuilder mapGroup)
    {
        mapGroup.MapPost(
            "/", 
            async (
                  adLotfBuildMakerContext dbContext
                , HybridCache             cache
                , CreateRuneRequestDto    apiRequest
                , ClaimsPrincipal         user
            ) =>
            {
                bool isWikiAccessBad = !UserClaimsHelper.CheckIsWikiAccessGranted(user);
                if (isWikiAccessBad)
                {
                    return Results.Unauthorized();
                }

                var idOfNewRune = Guid.NewGuid();

                var newRuneEntity = new Rune
                {
                      Id               = idOfNewRune
                    , Name             = apiRequest.Name
                    , RuneShape        = RuneShapesEnumCasting.ParseFromApiString(apiRequest.RuneShape)
                    , WeaponEffectText = apiRequest.WeaponEffectText
                    , ShieldEffectText = apiRequest.ShieldEffectText
                }; 
              
                dbContext.Runes.Add(newRuneEntity);
                await dbContext.SaveChangesAsync();

                await RunesApiCacheHelper.RefreshCachesOnRuneUpdatedAsync(newRuneEntity, cache);

                var result = new CreateRuneResponseDto(
                      Id              : idOfNewRune
                    , Name            : apiRequest.Name
                    , RuneShape       : apiRequest.RuneShape
                    , WeaponEffectText: apiRequest.WeaponEffectText
                    , ShieldEffectText: apiRequest.ShieldEffectText
                );
                
                return Results.CreatedAtRoute(
                      routeName  : RuneEndpointNames.GetSingleRune
                    , routeValues: new { id = idOfNewRune }
                    , value      : result 
                );
            }
        )        
        .RequireAuthorization()
        .Produces<CreateRuneResponseDto>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .Produces(StatusCodes.Status401Unauthorized)
        .AddOpenApiOperationTransformer((operation, context, cancelToken) =>
        {
            // TODO: document enum appropriately, in a dedicated swagger field
            operation?.Description = RuneEndpointNames.RuneShapeEnumDescription;
            return Task.CompletedTask;
        })
        .WithRequestTimeout(policyName: "api-write");
    }
}

