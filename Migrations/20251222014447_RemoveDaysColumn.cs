using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rent.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDaysColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Days",
                table: "Rentals");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Days",
                table: "Rentals",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
