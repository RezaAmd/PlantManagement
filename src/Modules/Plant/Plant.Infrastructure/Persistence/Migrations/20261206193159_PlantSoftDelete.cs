using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Plant.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PlantSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "DeletedAt",
                schema: "plant",
                table: "Plants",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "plant",
                table: "Plants");
        }
    }
}
