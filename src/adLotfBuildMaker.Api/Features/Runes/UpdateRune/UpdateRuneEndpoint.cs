using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Features.Items.UpdateRune;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using adLotfBuildMaker.Api.Models.Runes;
using Microsoft.Extensions.Caching.Hybrid;

namespace adLotfBuildMaker.Api.Features.Runes.CreateRune;


public static class UpdateSingleRuneEndpoint
{
    // PUT api/v1/runes/{id}
    public static void MapUpdateSingleRune(this IEndpointRouteBuilder mapGroup)
    {
        mapGroup.MapPut(
            "/{id}", 
            async (
                  adLotfBuildMakerContext dbContext
                , HybridCache             cache
                , UpdateRuneRequestDto    apiRequest
                , Guid                    id
                , ClaimsPrincipal         user
            ) =>
            {
                bool isWikiAccessBad = !UserClaimsHelper.CheckIsWikiAccessGranted(user);
                if (isWikiAccessBad)
                {
                    return Results.Unauthorized();
                }

                var existingRune = await dbContext.Runes.FindAsync(id);
                if (existingRune is null)
                {
                    return Results.NotFound();
                }

                existingRune.Name             = apiRequest.Name;
                existingRune.RuneShape        =  RuneShapesEnumCasting.ParseFromApiString(apiRequest.RuneShape);
                existingRune.WeaponEffectText = apiRequest.WeaponEffectText;
                existingRune.ShieldEffectText = apiRequest.ShieldEffectText;

                await dbContext.SaveChangesAsync();
                await RunesApiCacheHelper.RefreshCachesOnRuneUpdatedAsync(existingRune, cache);

                return Results.NoContent();
            }
        )
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesValidationProblem()
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status404NotFound)
        .AddOpenApiOperationTransformer((operation, context, cancelToken) =>
        {
            // TODO: document enum appropriately, in a dedicated swagger field
            operation?.Description = RuneEndpointNames.RuneShapeEnumDescription;
            return Task.CompletedTask;
        })
        .WithRequestTimeout(policyName: "api-write");
    }
}

