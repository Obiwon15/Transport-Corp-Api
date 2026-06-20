using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class ewalletUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PayTypeDiscription",
                table: "WalletTransaction",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "OldBalance",
                table: "Wallet",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Wallet",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WalletLastUpdated",
                table: "Wallet",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PayTypeDiscription",
                table: "WalletTransaction");

            migrationBuilder.DropColumn(
                name: "OldBalance",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "WalletLastUpdated",
                table: "Wallet");
        }
    }
}
