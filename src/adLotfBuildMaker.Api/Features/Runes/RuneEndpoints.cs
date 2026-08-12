using adLotfBuildMaker.Api.Features.Runes.GetRune;
using adLotfBuildMaker.Api.Features.Runes.GetRunes;

namespace adLotfBuildMaker.Api.Features.Runes;

public static class ItemsEndpoints
{
    public static void MapRunesApi(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/runes");

        group.MapGetMultipleRunes();
        group.MapGetSingleRune();

        // ??
        // group.MapCreateItem();
        // group.MapUpdateItem();
        // group.MapDeleteItem();
    }
}