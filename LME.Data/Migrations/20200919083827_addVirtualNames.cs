using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addVirtualNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_ItemCategories_ItemCategoryID",
                table: "InventoryItems");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_ItemCategoryID",
                table: "InventoryItems");

            migrationBuilder.RenameColumn(
                name: "ItemDefaultWarehouseBin",
                table: "InventoryItems",
                newName: "ItemTypeName");

            migrationBuilder.RenameColumn(
                name: "ItemDefaultWarehouse",
                table: "InventoryItems",
                newName: "ItemFamilyName");

            migrationBuilder.AlterColumn<int>(
                name: "ItemTypeId",
                table: "InventoryItems",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ItemFamilyID",
                table: "InventoryItems",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemCategoryName",
                table: "InventoryItems",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemDefaultWarehouseBinID",
                table: "InventoryItems",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ItemDefaultWarehouseBinName",
                table: "InventoryItems",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemDefaultWarehouseID",
                table: "InventoryItems",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ItemDefaultWarehouseName",
                table: "InventoryItems",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemCategoryName",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ItemDefaultWarehouseBinID",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ItemDefaultWarehouseBinName",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ItemDefaultWarehouseID",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ItemDefaultWarehouseName",
                table: "InventoryItems");

            migrationBuilder.RenameColumn(
                name: "ItemTypeName",
                table: "InventoryItems",
                newName: "ItemDefaultWarehouseBin");

            migrationBuilder.RenameColumn(
                name: "ItemFamilyName",
                table: "InventoryItems",
                newName: "ItemDefaultWarehouse");

            migrationBuilder.AlterColumn<string>(
                name: "ItemTypeId",
                table: "InventoryItems",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<string>(
                name: "ItemFamilyID",
                table: "InventoryItems",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_ItemCategoryID",
                table: "InventoryItems",
                column: "ItemCategoryID");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_ItemCategories_ItemCategoryID",
                table: "InventoryItems",
                column: "ItemCategoryID",
                principalTable: "ItemCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
