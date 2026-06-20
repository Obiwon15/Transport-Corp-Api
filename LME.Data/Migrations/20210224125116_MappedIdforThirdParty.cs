using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class MappedIdforThirdParty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MappedId",
                table: "Terminal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MappedId",
                table: "State",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "SeatManagement",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MappedId",
                table: "Terminal");

            migrationBuilder.DropColumn(
                name: "MappedId",
                table: "State");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "SeatManagement");
        }
    }
}
