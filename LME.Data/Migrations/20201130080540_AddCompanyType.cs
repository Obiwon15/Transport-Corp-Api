using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class AddCompanyType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyType",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "CompanyType",
                table: "InventoryRequests");

            migrationBuilder.AddColumn<int>(
                name: "CompanyTypeId",
                table: "MaintenanceRequest",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyTypeId",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CompanyTypes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyTypes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_CompanyTypeId",
                table: "MaintenanceRequest",
                column: "CompanyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryRequests_CompanyTypeId",
                table: "InventoryRequests",
                column: "CompanyTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryRequests_CompanyTypes_CompanyTypeId",
                table: "InventoryRequests",
                column: "CompanyTypeId",
                principalTable: "CompanyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequest_CompanyTypes_CompanyTypeId",
                table: "MaintenanceRequest",
                column: "CompanyTypeId",
                principalTable: "CompanyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryRequests_CompanyTypes_CompanyTypeId",
                table: "InventoryRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceRequest_CompanyTypes_CompanyTypeId",
                table: "MaintenanceRequest");

            migrationBuilder.DropTable(
                name: "CompanyTypes");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceRequest_CompanyTypeId",
                table: "MaintenanceRequest");

            migrationBuilder.DropIndex(
                name: "IX_InventoryRequests_CompanyTypeId",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "CompanyTypeId",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "CompanyTypeId",
                table: "InventoryRequests");

            migrationBuilder.AddColumn<int>(
                name: "CompanyType",
                table: "MaintenanceRequest",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyType",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: 0);
        }
    }
}
