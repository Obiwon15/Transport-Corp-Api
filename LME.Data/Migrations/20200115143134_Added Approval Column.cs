using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class AddedApprovalColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "WalletTransaction",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IsApprovedBy",
                table: "WalletTransaction",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "IsApprovedDate",
                table: "WalletTransaction",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCaptured",
                table: "WalletTransaction",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "WalletTransaction",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IsVerifiedBy",
                table: "WalletTransaction",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "IsVerifiedDate",
                table: "WalletTransaction",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "IsApprovedBy",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "IsApprovedDate",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "IsCaptured",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "IsVerifiedBy",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "IsVerifiedDate",
                table: "WalletTransaction");
        }
    }
}
