using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScootyShop.Migrations
{
    /// <inheritdoc />
    public partial class AddScooterImageUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "ScooterTables",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScooterTables_Slug",
                table: "ScooterTables",
                column: "Slug",
                unique: true,
                filter: "[Slug] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ScooterTables_Slug",
                table: "ScooterTables");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "ScooterTables");
        }
    }
}
