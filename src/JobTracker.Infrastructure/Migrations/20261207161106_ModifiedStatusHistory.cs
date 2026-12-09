using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModifiedStatusHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "StatusHistories",
                newName: "PreviousStatus");

            migrationBuilder.AddColumn<int>(
                name: "NewStatus",
                table: "StatusHistories",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NewStatus",
                table: "StatusHistories");

            migrationBuilder.RenameColumn(
                name: "PreviousStatus",
                table: "StatusHistories",
                newName: "Status");
        }
    }
}
