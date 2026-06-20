using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addAgentToCommission : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AgentId",
                table: "AgentCommission",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AgentCommission_AgentId",
                table: "AgentCommission",
                column: "AgentId");

            migrationBuilder.AddForeignKey(
                name: "FK_AgentCommission_Agent_AgentId",
                table: "AgentCommission",
                column: "AgentId",
                principalTable: "Agent",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgentCommission_Agent_AgentId",
                table: "AgentCommission");

            migrationBuilder.DropIndex(
                name: "IX_AgentCommission_AgentId",
                table: "AgentCommission");

            migrationBuilder.DropColumn(
                name: "AgentId",
                table: "AgentCommission");
        }
    }
}
