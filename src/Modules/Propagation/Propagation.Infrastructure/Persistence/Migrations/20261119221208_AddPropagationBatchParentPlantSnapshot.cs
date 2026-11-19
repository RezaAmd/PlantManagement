using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Propagation.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPropagationBatchParentPlantSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ParentPlantSnapshot",
                schema: "propagation",
                table: "Batches",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParentPlantSnapshot",
                schema: "propagation",
                table: "Batches");
        }
    }
}
