using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class commissionAndDiscount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Commission",
                table: "AgentCommission",
                newName: "Value");

            migrationBuilder.AddColumn<decimal>(
                name: "Discount",
                table: "AgentCommission",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discount",
                table: "AgentCommission");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "AgentCommission",
                newName: "Commission");
        }
    }
}
