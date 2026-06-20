using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class Copon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "TerminalId",
            //    table: "Coupon",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<int>(
            //    name: "UserId",
            //    table: "Coupon",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<string>(
            //    name: "reference",
            //    table: "Coupon",
            //    nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "TerminalId",
            //    table: "Coupon");

            //migrationBuilder.DropColumn(
            //    name: "UserId",
            //    table: "Coupon");

            //migrationBuilder.DropColumn(
            //    name: "reference",
            //    table: "Coupon");
        }
    }
}
