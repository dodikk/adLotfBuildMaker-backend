// using adLotfBuildMaker.Api.Data.Configurations;
using adLotfBuildMaker.Api.Models;
using adLotfBuildMaker.Api.Models.GameBuilds;
using adLotfBuildMaker.Api.Models.Runes;
using adLotfBuildMaker.Api.Models.Spells;
using adLotfBuildMaker.Api.Models.Weapons;
using adLotfBuildMaker.Api.Models.WeaponScaling;
using adLotfBuildMaker.Api.Models.WeaponSocketing;
using Microsoft.EntityFrameworkCore;

namespace adLotfBuildMaker.Api.Data;

public class adLotfBuildMakerContext(
    DbContextOptions<adLotfBuildMakerContext> options
): DbContext(options)
{
    // public DbSet<Item> Items => Set<Item>();

    // public DbSet<Category> Categories => Set<Category>();

    public DbSet<Rune> Runes => Set<Rune>();
    public DbSet<Weapon> Weapons => Set<Weapon>();
    public DbSet<WeaponSocketSlot> SocketSlotsOfWeapon => Set<WeaponSocketSlot>();
    public DbSet<Spell> Spells => Set<Spell>();

    public DbSet<Build> Builds => Set<Build>();
    public DbSet<EquippedSpell> EquippedSpells => Set<EquippedSpell>();
    public DbSet<SocketedWeapon> EquippedWeaponSockets => Set<SocketedWeapon>();
    public DbSet<WeaponScalingCategory> ScalingByWeapon => Set<WeaponScalingCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // modelBuilder.ApplyConfigurationsFromAssembly(typeof(ItemEntityConfiguration).Assembly);
    }
}
