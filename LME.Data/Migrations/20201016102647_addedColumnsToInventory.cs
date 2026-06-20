using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addedColumnsToInventory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuantityInStock",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "QuantityRemaining",
                table: "InventoryItems");

            migrationBuilder.AddColumn<int>(
                name: "QuantityInStock",
                table: "Inventory",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QuantityRemaining",
                table: "Inventory",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuantityInStock",
                table: "Inventory");

            migrationBuilder.DropColumn(
                name: "QuantityRemaining",
                table: "Inventory");

            migrationBuilder.AddColumn<int>(
                name: "QuantityInStock",
                table: "InventoryItems",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QuantityRemaining",
                table: "InventoryItems",
                nullable: false,
                defaultValue: 0);
        }
    }
}
