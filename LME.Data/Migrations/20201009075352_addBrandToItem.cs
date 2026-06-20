using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addBrandToItem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemCategoryName",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ItemFamilyName",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ItemTypeName",
                table: "InventoryItems");

            migrationBuilder.AddColumn<int>(
                name: "BrandTypeID",
                table: "InventoryItems",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BrandTypeID",
                table: "InventoryItems");

            migrationBuilder.AddColumn<string>(
                name: "ItemCategoryName",
                table: "InventoryItems",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemFamilyName",
                table: "InventoryItems",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemTypeName",
                table: "InventoryItems",
                nullable: true);
        }
    }
}
