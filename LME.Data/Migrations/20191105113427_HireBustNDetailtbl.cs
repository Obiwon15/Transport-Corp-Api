using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class HireBustNDetailtbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Saturday",
                table: "FareCalendar",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Sunday",
                table: "FareCalendar",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HireBus",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    DepartureAddress = table.Column<string>(nullable: true),
                    DestinationAddress = table.Column<string>(nullable: true),
                    Amount = table.Column<decimal>(nullable: false),
                    VehicleId = table.Column<int>(nullable: false),
                    DriverCode = table.Column<string>(nullable: true),
                    DepartureDate = table.Column<DateTime>(nullable: false),
                    UserLocationId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HireBus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HireBus_Vehicle_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HirePassenger",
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
                    PhoneNo = table.Column<string>(nullable: true),
                    NokName = table.Column<string>(nullable: true),
                    NokPhone = table.Column<string>(nullable: true),
                    HireBusId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HirePassenger", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HireBus_VehicleId",
                table: "HireBus",
                column: "VehicleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HireBus");

            migrationBuilder.DropTable(
                name: "HirePassenger");

            migrationBuilder.DropColumn(
                name: "Saturday",
                table: "FareCalendar");

            migrationBuilder.DropColumn(
                name: "Sunday",
                table: "FareCalendar");
        }
    }
}
