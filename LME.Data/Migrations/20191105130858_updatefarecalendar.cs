using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class updatefarecalendar : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Friday",
                table: "FareCalendar",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Monday",
                table: "FareCalendar",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Thursday",
                table: "FareCalendar",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Tuesday",
                table: "FareCalendar",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Wednesday",
                table: "FareCalendar",
                nullable: true);
            migrationBuilder.AddColumn<bool>(
                name: "Saturday",
                table: "FareCalendar",
                nullable: true);
            migrationBuilder.AddColumn<bool>(
                name: "Sunday",
                table: "FareCalendar",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Friday",
                table: "FareCalendar");

            migrationBuilder.DropColumn(
                name: "Monday",
                table: "FareCalendar");

            migrationBuilder.DropColumn(
                name: "Thursday",
                table: "FareCalendar");

            migrationBuilder.DropColumn(
                name: "Tuesday",
                table: "FareCalendar");

            migrationBuilder.DropColumn(
                name: "Wednesday",
                table: "FareCalendar");
            migrationBuilder.DropColumn(
                name: "Saturday",
                table: "FareCalendar");
            migrationBuilder.DropColumn(
                name: "Sunday",
                table: "FareCalendar");
        }
    }
}
