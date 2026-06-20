using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class Exptodrivercolumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "InsuranceExpiration",
                table: "Vehicle",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LicenseExpiration",
                table: "Vehicle",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RoadWorthinessDate",
                table: "Vehicle",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RoadWorthinessExpiration",
                table: "Vehicle",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InsuranceExpiration",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "LicenseExpiration",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "RoadWorthinessDate",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "RoadWorthinessExpiration",
                table: "Vehicle");
        }
    }
}
