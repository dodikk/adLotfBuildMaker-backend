using adLotfBuildMaker.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace adLotfBuildMaker.Api.Features.Categories.GetCategories;

public static class GetCategoriesEndpoint
{
    public static void MapGetCategories(this IEndpointRouteBuilder app)
    {
        // GET /categories
        app.MapGet("/", async (adLotfBuildMakerContext dbContext) =>
            await dbContext.Categories
                     .Select(category => new CategoryDto(category.Id, category.Name))
                     .AsNoTracking()
                     .ToListAsync())
        .Produces<List<CategoryDto>>();
    }
}
