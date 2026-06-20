using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addTransloaded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TransloadedBy",
                table: "JourneyManagement",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransloadedDate",
                table: "JourneyManagement",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransloadedBy",
                table: "JourneyManagement");

            migrationBuilder.DropColumn(
                name: "TransloadedDate",
                table: "JourneyManagement");
        }
    }
}
