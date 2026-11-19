using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScootyShop.Migrations
{
    /// <inheritdoc />
    public partial class AddScooterSpecs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScooterSpecs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ScooterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TopSpeedKmh = table.Column<int>(type: "int", nullable: false),
                    RangeKm = table.Column<int>(type: "int", nullable: false),
                    PowerWatts = table.Column<int>(type: "int", nullable: false),
                    Modes = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScooterSpecs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScooterSpecs_ScooterTables_ScooterId",
                        column: x => x.ScooterId,
                        principalTable: "ScooterTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScooterSpecs_ScooterId",
                table: "ScooterSpecs",
                column: "ScooterId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScooterSpecs");
        }
    }
}
