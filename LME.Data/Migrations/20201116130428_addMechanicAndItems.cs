using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addMechanicAndItems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ItemFourID",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemThreeID",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemTwoID",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MechanicID",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemFourID",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "ItemThreeID",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "ItemTwoID",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "MechanicID",
                table: "InventoryRequests");
        }
    }
}
