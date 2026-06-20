using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class AddCompanyTypeInMainReq : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceRequest_CompanyTypes_CompanyTypeId",
                table: "MaintenanceRequest");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceRequest_CompanyTypeId",
                table: "MaintenanceRequest");

            migrationBuilder.RenameColumn(
                name: "CompanyTypeId",
                table: "MaintenanceRequest",
                newName: "CompanyTypeID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CompanyTypeID",
                table: "MaintenanceRequest",
                newName: "CompanyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequest_CompanyTypeId",
                table: "MaintenanceRequest",
                column: "CompanyTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequest_CompanyTypes_CompanyTypeId",
                table: "MaintenanceRequest",
                column: "CompanyTypeId",
                principalTable: "CompanyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
