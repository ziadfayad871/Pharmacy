using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PurchaseDetails_MedicineId",
                table: "PurchaseDetails");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseDetails_MedicineId",
                table: "PurchaseDetails",
                column: "MedicineId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PurchaseDetails_MedicineId",
                table: "PurchaseDetails");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseDetails_MedicineId",
                table: "PurchaseDetails",
                column: "MedicineId",
                unique: true);
        }
    }
}
