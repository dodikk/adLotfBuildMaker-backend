using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using adLotfBuildMaker.Api.Models.Runes;

namespace adLotfBuildMaker.Api.Features.Runes.CreateRune;


public static class GetSingleRuneEndpoint
{
    // GET api/v1/runes/{id}
    public static void MapGetSingleRune(this IEndpointRouteBuilder mapGroup)
    {
        mapGroup.MapPost(
            "/", 
            async (
                  adLotfBuildMakerContext dbContext
                , CreateRuneRequestDto apiRequest
            ) =>
            {
                var idOfNewRune = Guid.NewGuid();

                var newRuneEntity = new Rune
                {
                      Id = idOfNewRune
                    , Name = apiRequest.Name
                    , RuneShape = apiRequest.RuneShape
                    , WeaponEffectText = apiRequest.WeaponEffectText
                    , ShieldEffectText = apiRequest.ShieldEffectText
                }; 
              
                dbContext.Runes.Add(newRuneEntity);
                await dbContext.SaveChangesAsync();

                var result = new CreateRuneResponseDto(
                    Id: idOfNewRune
                    , Name: apiRequest.Name
                    , RuneShape: apiRequest.RuneShape
                    , WeaponEffectText: apiRequest.WeaponEffectText
                    , ShieldEffectText: apiRequest.ShieldEffectText
                );
                
                return Results.CreatedAtRoute(
                      routeName: RuneEndpointNames.GetSingleRune
                    , routeValues: new { id = idOfNewRune }
                    , value: result 
                );
            }
        )
        .RequireAuthorization()
        .Produces<CreateRuneResponseDto>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .Produces(StatusCodes.Status401Unauthorized);
    }
}

