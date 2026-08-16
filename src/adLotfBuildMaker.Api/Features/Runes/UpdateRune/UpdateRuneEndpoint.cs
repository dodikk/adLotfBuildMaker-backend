using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Features.Items.UpdateRune;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using adLotfBuildMaker.Api.Models.Runes;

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
                , UpdateRuneRequestDto apiRequest
                , Guid id
                , ClaimsPrincipal user
            ) =>
            {
                var userEmail = user?.FindFirstValue(JwtRegisteredClaimNames.Email);
                if (string.IsNullOrEmpty(userEmail))
                {
                    return Results.Unauthorized();
                }

                var existingRune = await dbContext.Runes.FindAsync(id);
                if (existingRune is null)
                {
                    return Results.NotFound();
                }

                existingRune.Name = apiRequest.Name;
                existingRune.RuneShape =  RuneShapesEnumCasting.ParseFromApiString(apiRequest.RuneShape);
                existingRune.WeaponEffectText = apiRequest.WeaponEffectText;
                existingRune.ShieldEffectText = apiRequest.ShieldEffectText;

                await dbContext.SaveChangesAsync();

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
        });
    }
}

