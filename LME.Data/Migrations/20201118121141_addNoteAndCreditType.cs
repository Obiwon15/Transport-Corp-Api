using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addNoteAndCreditType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "ServiceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "MaintenanceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreditType",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "InventoryRequests",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Note",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "CreditType",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "InventoryRequests");
        }
    }
}
