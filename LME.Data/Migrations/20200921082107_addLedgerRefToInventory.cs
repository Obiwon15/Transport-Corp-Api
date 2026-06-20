using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addLedgerRefToInventory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GLItemSalesAccount",
                table: "InventoryItems",
                newName: "GLItemSalesAccountName");

            migrationBuilder.RenameColumn(
                name: "GLItemInventoryAccount",
                table: "InventoryItems",
                newName: "GLItemInventoryAccountName");

            migrationBuilder.RenameColumn(
                name: "GLItemCOGSAccount",
                table: "InventoryItems",
                newName: "GLItemCOGSAccountName");

            migrationBuilder.AddColumn<int>(
                name: "GLItemCOGSAccountId",
                table: "InventoryItems",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GLItemInventoryAccountId",
                table: "InventoryItems",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GLItemSalesAccountId",
                table: "InventoryItems",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GLItemCOGSAccountId",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "GLItemInventoryAccountId",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "GLItemSalesAccountId",
                table: "InventoryItems");

            migrationBuilder.RenameColumn(
                name: "GLItemSalesAccountName",
                table: "InventoryItems",
                newName: "GLItemSalesAccount");

            migrationBuilder.RenameColumn(
                name: "GLItemInventoryAccountName",
                table: "InventoryItems",
                newName: "GLItemInventoryAccount");

            migrationBuilder.RenameColumn(
                name: "GLItemCOGSAccountName",
                table: "InventoryItems",
                newName: "GLItemCOGSAccount");
        }
    }
}
