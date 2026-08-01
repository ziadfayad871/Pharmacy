using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateInventoryLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "InventoryLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StockAfter",
                table: "InventoryLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StockBefore",
                table: "InventoryLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLogs_MedicineId",
                table: "InventoryLogs",
                column: "MedicineId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryLogs_Medicines_MedicineId",
                table: "InventoryLogs",
                column: "MedicineId",
                principalTable: "Medicines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryLogs_Medicines_MedicineId",
                table: "InventoryLogs");

            migrationBuilder.DropIndex(
                name: "IX_InventoryLogs_MedicineId",
                table: "InventoryLogs");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "InventoryLogs");

            migrationBuilder.DropColumn(
                name: "StockAfter",
                table: "InventoryLogs");

            migrationBuilder.DropColumn(
                name: "StockBefore",
                table: "InventoryLogs");
        }
    }
}
