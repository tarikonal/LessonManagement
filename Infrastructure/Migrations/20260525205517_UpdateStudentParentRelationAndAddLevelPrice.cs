using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStudentParentRelationAndAddLevelPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Families_FamilyId",
                table: "Students");

            migrationBuilder.AlterColumn<Guid>(
                name: "FamilyId",
                table: "Students",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.CreateTable(
                name: "LevelPrices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: true),
                    EklemeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EkleyenKullaniciId = table.Column<Guid>(type: "uuid", nullable: true),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    GuncelleyenKullaniciId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LevelPrices", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "LevelPrices",
                columns: new[] { "Id", "AktifMi", "EklemeTarihi", "EkleyenKullaniciId", "GuncellemeTarihi", "GuncelleyenKullaniciId", "Level", "Price" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), true, null, null, null, null, 0, 5000m },
                    { new Guid("22222222-2222-2222-2222-222222222222"), true, null, null, null, null, 1, 6000m },
                    { new Guid("33333333-3333-3333-3333-333333333333"), true, null, null, null, null, 2, 6500m },
                    { new Guid("44444444-4444-4444-4444-444444444444"), true, null, null, null, null, 3, 7000m },
                    { new Guid("55555555-5555-5555-5555-555555555555"), true, null, null, null, null, 4, 7500m },
                    { new Guid("66666666-6666-6666-6666-666666666666"), true, null, null, null, null, 5, 8000m },
                    { new Guid("77777777-7777-7777-7777-777777777777"), true, null, null, null, null, 6, 9000m },
                    { new Guid("88888888-8888-8888-8888-888888888888"), true, null, null, null, null, 7, 10000m },
                    { new Guid("99999999-9999-9999-9999-999999999999"), true, null, null, null, null, 8, 5500m }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Families_FamilyId",
                table: "Students",
                column: "FamilyId",
                principalTable: "Families",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Families_FamilyId",
                table: "Students");

            migrationBuilder.DropTable(
                name: "LevelPrices");

            migrationBuilder.AlterColumn<Guid>(
                name: "FamilyId",
                table: "Students",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Families_FamilyId",
                table: "Students",
                column: "FamilyId",
                principalTable: "Families",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
