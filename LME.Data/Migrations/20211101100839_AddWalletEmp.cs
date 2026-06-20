using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class AddWalletEmp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AmountType",
                table: "WalletTransaction",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "WalletTransaction",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TransCode",
                table: "WalletTransaction",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Wallet",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "AspNetUsers",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmountType",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "TransCode",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "AspNetUsers");
        }
    }
}
