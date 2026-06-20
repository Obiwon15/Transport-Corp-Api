using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addMoreColumnsToRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RequestedBy",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "isApproved",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isCaptured",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isVerified",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestedBy",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "isApproved",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "isCaptured",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "isVerified",
                table: "InventoryRequests");
        }
    }
}
