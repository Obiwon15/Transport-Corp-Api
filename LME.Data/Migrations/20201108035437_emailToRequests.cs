using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class emailToRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RequesterEmail",
                table: "ServiceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequesterEmail",
                table: "MaintenanceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequesterEmail",
                table: "InventoryRequests",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequesterEmail",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "RequesterEmail",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "RequesterEmail",
                table: "InventoryRequests");
        }
    }
}
