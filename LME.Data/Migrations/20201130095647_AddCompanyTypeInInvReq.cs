using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class AddCompanyTypeInInvReq : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryRequests_CompanyTypes_CompanyTypeId",
                table: "InventoryRequests");

            migrationBuilder.DropIndex(
                name: "IX_InventoryRequests_CompanyTypeId",
                table: "InventoryRequests");

            migrationBuilder.RenameColumn(
                name: "CompanyTypeId",
                table: "InventoryRequests",
                newName: "CompanyTypeID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CompanyTypeID",
                table: "InventoryRequests",
                newName: "CompanyTypeId");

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
        }
    }
}
