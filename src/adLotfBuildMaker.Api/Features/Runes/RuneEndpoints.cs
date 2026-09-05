using adLotfBuildMaker.Api.Features.Runes.CreateRune;
using adLotfBuildMaker.Api.Features.Runes.DeleteRune;
using adLotfBuildMaker.Api.Features.Runes.GetRune;
using adLotfBuildMaker.Api.Features.Runes.GetRunes;

namespace adLotfBuildMaker.Api.Features.Runes;

public static class ItemsEndpoints
{
    public static void MapRunesApi(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v1/runes");

        group.MapGetMultipleRunes();
        group.MapGetSingleRune();
        group.MapCreateSingleRune();
        group.MapUpdateSingleRune();
        group.MapDeleteRune();
        group.MapDeleteMultipleRunes();
    }
}