using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClassroomCodeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Classroom",
                table: "Students");

            migrationBuilder.AddColumn<Guid>(
                name: "ClassroomId",
                table: "Students",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Classrooms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: true),
                    EklemeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EkleyenKullaniciId = table.Column<Guid>(type: "uuid", nullable: true),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    GuncelleyenKullaniciId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classrooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classrooms_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Classrooms",
                columns: new[] { "Id", "AktifMi", "BranchId", "EklemeTarihi", "EkleyenKullaniciId", "GuncellemeTarihi", "GuncelleyenKullaniciId", "Name" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-1111-1111-1111-aaaaaaaaaaaa"), true, new Guid("933a2aae-06a1-4885-a9e3-5b41a9871f21"), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "10-A" },
                    { new Guid("bbbbbbbb-2222-2222-2222-bbbbbbbbbbbb"), true, new Guid("e643295b-d437-4cb8-99ae-6a0b9412253e"), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "B2-Güz" },
                    { new Guid("cccccccc-3333-3333-3333-cccccccccccc"), true, new Guid("933a2aae-06a1-4885-a9e3-5b41a9871f21"), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "Prep-1" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_ClassroomId",
                table: "Students",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_BranchId",
                table: "Classrooms",
                column: "BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Classrooms_ClassroomId",
                table: "Students",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Classrooms_ClassroomId",
                table: "Students");

            migrationBuilder.DropTable(
                name: "Classrooms");

            migrationBuilder.DropIndex(
                name: "IX_Students_ClassroomId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "ClassroomId",
                table: "Students");

            migrationBuilder.AddColumn<string>(
                name: "Classroom",
                table: "Students",
                type: "text",
                nullable: true);
        }
    }
}
