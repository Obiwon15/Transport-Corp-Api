using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class add_Company_to_roles_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanyInfoId",
                table: "AspNetRoles",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_CompanyInfoId",
                table: "AspNetRoles",
                column: "CompanyInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoles_CompanyInfo_CompanyInfoId",
                table: "AspNetRoles",
                column: "CompanyInfoId",
                principalTable: "CompanyInfo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoles_CompanyInfo_CompanyInfoId",
                table: "AspNetRoles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_CompanyInfoId",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "CompanyInfoId",
                table: "AspNetRoles");
        }
    }
}
