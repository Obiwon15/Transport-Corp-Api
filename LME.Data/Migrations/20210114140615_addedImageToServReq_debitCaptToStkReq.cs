using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addedImageToServReq_debitCaptToStkReq : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "ServiceRequest",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DebitCaptured",
                table: "InventoryRequests",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "DebitCaptured",
                table: "InventoryRequests");
        }
    }
}
