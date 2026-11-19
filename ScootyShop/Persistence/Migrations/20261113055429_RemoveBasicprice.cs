using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScootyShop.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBasicprice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BasePrice",
                table: "ScooterTables");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BasePrice",
                table: "ScooterTables",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
