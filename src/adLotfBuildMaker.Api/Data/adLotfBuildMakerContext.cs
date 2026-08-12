using adLotfBuildMaker.Api.Data.Configurations;
using adLotfBuildMaker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace adLotfBuildMaker.Api.Data;

public class adLotfBuildMakerContext(
    DbContextOptions<adLotfBuildMakerContext> options
): DbContext(options)
{
    // public DbSet<Item> Items => Set<Item>();

    // public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ItemEntityConfiguration).Assembly);
    }
}
