using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class removeforeignkeycommission : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Agent_AgentCommission_AgentCommissionId",
                table: "Agent");

            migrationBuilder.DropIndex(
                name: "IX_Agent_AgentCommissionId",
                table: "Agent");

            migrationBuilder.DropColumn(
                name: "AgentCommissionId",
                table: "Agent");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AgentCommissionId",
                table: "Agent",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Agent_AgentCommissionId",
                table: "Agent",
                column: "AgentCommissionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Agent_AgentCommission_AgentCommissionId",
                table: "Agent",
                column: "AgentCommissionId",
                principalTable: "AgentCommission",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
