using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace adLotfBuildMaker.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Builds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    StatsStrength = table.Column<int>(type: "integer", nullable: false),
                    StatsDexterity = table.Column<int>(type: "integer", nullable: false),
                    StatsRadiance = table.Column<int>(type: "integer", nullable: false),
                    StatsInferno = table.Column<int>(type: "integer", nullable: false),
                    StatsLife = table.Column<int>(type: "integer", nullable: false),
                    StatsStamina = table.Column<int>(type: "integer", nullable: false),
                    PrimaryWeaponId = table.Column<Guid>(type: "uuid", nullable: true),
                    OffhandWeaponId = table.Column<Guid>(type: "uuid", nullable: true),
                    RangeddWeaponId = table.Column<Guid>(type: "uuid", nullable: true),
                    FirstRingId = table.Column<Guid>(type: "uuid", nullable: true),
                    SecondRingId = table.Column<Guid>(type: "uuid", nullable: true),
                    NecklaceId = table.Column<Guid>(type: "uuid", nullable: true),
                    HeadArmorId = table.Column<Guid>(type: "uuid", nullable: true),
                    BodyArmorId = table.Column<Guid>(type: "uuid", nullable: true),
                    HandsArmorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LegsArmorId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Builds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Runes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RuneShape = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    WeaponEffectText = table.Column<string>(type: "text", nullable: false),
                    ShieldEffectText = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Runes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Spells",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    RequiredRadiance = table.Column<int>(type: "integer", nullable: false),
                    RequiredInferno = table.Column<int>(type: "integer", nullable: false),
                    RequiredStrength = table.Column<int>(type: "integer", nullable: false),
                    RequiredDexterity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Spells", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Weapons",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    WeaponTrait = table.Column<int>(type: "integer", nullable: false),
                    WeaponCategory = table.Column<int>(type: "integer", nullable: false),
                    RequiredStrength = table.Column<int>(type: "integer", nullable: false),
                    RequiredDexterity = table.Column<int>(type: "integer", nullable: false),
                    RequiredRadiance = table.Column<int>(type: "integer", nullable: false),
                    RequiredInferno = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Weapons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EquippedSpells",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BuildId = table.Column<Guid>(type: "uuid", nullable: false),
                    SpellId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquippedSpells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquippedSpells_Builds_BuildId",
                        column: x => x.BuildId,
                        principalTable: "Builds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EquippedSpells_Spells_SpellId",
                        column: x => x.SpellId,
                        principalTable: "Spells",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EquippedWeaponSockets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BuildId = table.Column<Guid>(type: "uuid", nullable: false),
                    WeaponId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsOffhandWeapon = table.Column<bool>(type: "boolean", nullable: false),
                    RuneId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquippedWeaponSockets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquippedWeaponSockets_Builds_BuildId",
                        column: x => x.BuildId,
                        principalTable: "Builds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EquippedWeaponSockets_Runes_RuneId",
                        column: x => x.RuneId,
                        principalTable: "Runes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EquippedWeaponSockets_Weapons_WeaponId",
                        column: x => x.WeaponId,
                        principalTable: "Weapons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScalingByWeapon",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WeaponId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScalingCategoryValue = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScalingByWeapon", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScalingByWeapon_Weapons_WeaponId",
                        column: x => x.WeaponId,
                        principalTable: "Weapons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SocketSlotsOfWeapon",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RuneSlot = table.Column<int>(type: "integer", nullable: false),
                    WeaponId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnlockOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocketSlotsOfWeapon", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SocketSlotsOfWeapon_Weapons_WeaponId",
                        column: x => x.WeaponId,
                        principalTable: "Weapons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EquippedSpells_BuildId",
                table: "EquippedSpells",
                column: "BuildId");

            migrationBuilder.CreateIndex(
                name: "IX_EquippedSpells_SpellId",
                table: "EquippedSpells",
                column: "SpellId");

            migrationBuilder.CreateIndex(
                name: "IX_EquippedWeaponSockets_BuildId",
                table: "EquippedWeaponSockets",
                column: "BuildId");

            migrationBuilder.CreateIndex(
                name: "IX_EquippedWeaponSockets_RuneId",
                table: "EquippedWeaponSockets",
                column: "RuneId");

            migrationBuilder.CreateIndex(
                name: "IX_EquippedWeaponSockets_WeaponId",
                table: "EquippedWeaponSockets",
                column: "WeaponId");

            migrationBuilder.CreateIndex(
                name: "IX_ScalingByWeapon_WeaponId",
                table: "ScalingByWeapon",
                column: "WeaponId");

            migrationBuilder.CreateIndex(
                name: "IX_SocketSlotsOfWeapon_WeaponId",
                table: "SocketSlotsOfWeapon",
                column: "WeaponId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EquippedSpells");

            migrationBuilder.DropTable(
                name: "EquippedWeaponSockets");

            migrationBuilder.DropTable(
                name: "ScalingByWeapon");

            migrationBuilder.DropTable(
                name: "SocketSlotsOfWeapon");

            migrationBuilder.DropTable(
                name: "Spells");

            migrationBuilder.DropTable(
                name: "Builds");

            migrationBuilder.DropTable(
                name: "Runes");

            migrationBuilder.DropTable(
                name: "Weapons");
        }
    }
}
