using System.Security.Claims;
using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace adLotfBuildMaker.Api.Features.Runes.DeleteRune;

public static class DeleteRuneEndpoint
{
    public static void MapDeleteRune(this IEndpointRouteBuilder app)
    {
        // DELETE /items/122233-434d-43434....
        app.MapDelete("/{id}", async (
              Guid                    id
            , adLotfBuildMakerContext dbContext
            , HybridCache             cache
            , ClaimsPrincipal         user
        ) =>
        {
            bool isWikiAccessBad = !UserClaimsHelper.CheckIsWikiAccessGranted(user);
            if (isWikiAccessBad)
            {
                return Results.Unauthorized();
            }

            await dbContext.Runes
                     .Where(item => item.Id == id)
                     .ExecuteDeleteAsync();

            await cache.RemoveAsync(
                string.Format(RuneEndpointNames.CacheKeyFormatSingleRune, id)
            );
            await cache.RemoveByTagAsync(RuneEndpointNames.CacheTagRuneList);

            return Results.NoContent();
        })
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status401Unauthorized)
        .WithRequestTimeout(policyName: "api-write");
    }
}
