using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class corpAgent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AgentType",
                table: "Agent",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CompanyAddress",
                table: "Agent",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompanyEmail",
                table: "Agent",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "Agent",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompanyPhoneNumber",
                table: "Agent",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NatureOfBusiness",
                table: "Agent",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgentType",
                table: "Agent");

            migrationBuilder.DropColumn(
                name: "CompanyAddress",
                table: "Agent");

            migrationBuilder.DropColumn(
                name: "CompanyEmail",
                table: "Agent");

            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "Agent");

            migrationBuilder.DropColumn(
                name: "CompanyPhoneNumber",
                table: "Agent");

            migrationBuilder.DropColumn(
                name: "NatureOfBusiness",
                table: "Agent");
        }
    }
}
