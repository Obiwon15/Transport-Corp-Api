using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addVerifyby_approveby_issueby : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "ServiceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelledBy",
                table: "ServiceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IssuedBy",
                table: "ServiceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentApprovalBy",
                table: "ServiceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerifiedBy",
                table: "ServiceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "MaintenanceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelledBy",
                table: "MaintenanceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IssuedBy",
                table: "MaintenanceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentApprovalBy",
                table: "MaintenanceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerifiedBy",
                table: "MaintenanceRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelledBy",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IssuedBy",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentApprovalBy",
                table: "InventoryRequests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerifiedBy",
                table: "InventoryRequests",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "CancelledBy",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "IssuedBy",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "PaymentApprovalBy",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "VerifiedBy",
                table: "ServiceRequest");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "CancelledBy",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "IssuedBy",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "PaymentApprovalBy",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "VerifiedBy",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "CancelledBy",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "IssuedBy",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "PaymentApprovalBy",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "VerifiedBy",
                table: "InventoryRequests");
        }
    }
}
