using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class companyID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Warehouses",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "WarehouseBinTypes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "WarehouseBins",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "NextNumbers",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ItemTypes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ItemFamilies",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ItemCategories",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "InventoryItems",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "InventoryAdjustmentTypes",
                nullable: false,
                defaultValue: 0);
        }

           

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Warehouses");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "WarehouseBinTypes");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "WarehouseBins");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "NextNumbers");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ItemTypes");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ItemFamilies");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ItemCategories");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "InventoryAdjustmentTypes");
        }
    }
}
