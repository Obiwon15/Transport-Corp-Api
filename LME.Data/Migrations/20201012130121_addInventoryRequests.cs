using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addInventoryRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryIssues");

            migrationBuilder.RenameColumn(
                name: "ItemTypeID",
                table: "InventoryRequests",
                newName: "WarehouseID");

            migrationBuilder.RenameColumn(
                name: "DepartmentID",
                table: "InventoryRequests",
                newName: "WarehouseBinID");

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DriverID",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "IssuedDate",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ItemID",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceNumber",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Unit",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleRegID",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedDate",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "DriverID",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "IssuedDate",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "ItemID",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "ReferenceNumber",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "VehicleRegID",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "VerifiedDate",
                table: "InventoryRequests");

            migrationBuilder.RenameColumn(
                name: "WarehouseID",
                table: "InventoryRequests",
                newName: "ItemTypeID");

            migrationBuilder.RenameColumn(
                name: "WarehouseBinID",
                table: "InventoryRequests",
                newName: "DepartmentID");

            migrationBuilder.CreateTable(
                name: "InventoryIssues",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    InventoryID = table.Column<int>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IssuedDate = table.Column<DateTime>(nullable: false),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    Price = table.Column<decimal>(nullable: false),
                    Quantity = table.Column<int>(nullable: false),
                    ReferenceNumber = table.Column<string>(nullable: true),
                    Unit = table.Column<int>(nullable: false),
                    WarehouseBinID = table.Column<int>(nullable: false),
                    WarehouseID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryIssues", x => x.Id);
                });
        }
    }
}
