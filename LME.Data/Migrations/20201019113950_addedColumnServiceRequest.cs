using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addedColumnServiceRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "ServiceRequest");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "ServiceRequest",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "ServiceRequest",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Unit",
                table: "ServiceRequest",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "ServiceRequest");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "ServiceRequest",
                nullable: true);
        }
    }
}
