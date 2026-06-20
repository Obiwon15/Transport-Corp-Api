using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class DriverLicenseDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "InsuranceDate",
                table: "Vehicle",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LicenseDate",
                table: "Vehicle",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LicenseDate",
                table: "Driver",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InsuranceDate",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "LicenseDate",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "LicenseDate",
                table: "Driver");
        }
    }
}
