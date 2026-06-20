using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class wsupdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Note",
                table: "Workshop",
                newName: "WorkshopNote");

            migrationBuilder.AddColumn<int>(
                name: "ReleaseLocationId",
                table: "Workshop",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ReleaseNote",
                table: "Workshop",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReleaseLocationId",
                table: "Workshop");

            migrationBuilder.DropColumn(
                name: "ReleaseNote",
                table: "Workshop");

            migrationBuilder.RenameColumn(
                name: "WorkshopNote",
                table: "Workshop",
                newName: "Note");
        }
    }
}
