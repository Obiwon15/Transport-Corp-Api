using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class procrequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProcurementRequests",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    CompanyId = table.Column<int>(nullable: false),
                    RequestDate = table.Column<DateTime>(nullable: false),
                    ApprovedDate = table.Column<DateTime>(nullable: false),
                    IssuedDate = table.Column<DateTime>(nullable: false),
                    VerifiedDate = table.Column<DateTime>(nullable: false),
                    CancelledDate = table.Column<DateTime>(nullable: false),
                    ReferenceNumber = table.Column<string>(nullable: true),
                    WarehouseID = table.Column<int>(nullable: false),
                    WarehouseBinID = table.Column<int>(nullable: false),
                    ItemID = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: false),
                    Unit = table.Column<int>(nullable: false),
                    Price = table.Column<decimal>(nullable: false),
                    DepartmentID = table.Column<int>(nullable: false),
                    RequestedBy = table.Column<string>(nullable: true),
                    isCaptured = table.Column<bool>(nullable: false),
                    isVerified = table.Column<bool>(nullable: false),
                    isApproved = table.Column<bool>(nullable: false),
                    isIssued = table.Column<bool>(nullable: false),
                    IsCancelled = table.Column<bool>(nullable: false),
                    IssueId = table.Column<int>(nullable: false),
                    QuantityReleased = table.Column<int>(nullable: false),
                    QuantityInStock = table.Column<int>(nullable: false),
                    RequesterEmail = table.Column<string>(nullable: true),
                    ItemTwoID = table.Column<int>(nullable: true),
                    ItemThreeID = table.Column<int>(nullable: true),
                    ItemFourID = table.Column<int>(nullable: true),
                    CreditType = table.Column<string>(nullable: true),
                    Note = table.Column<string>(nullable: true),
                    VerifiedBy = table.Column<string>(nullable: true),
                    ApprovedBy = table.Column<string>(nullable: true),
                    PaymentApprovalBy = table.Column<string>(nullable: true),
                    IssuedBy = table.Column<string>(nullable: true),
                    CancelledBy = table.Column<string>(nullable: true),
                    TerminalId = table.Column<int>(nullable: false),
                    CompanyTypeID = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcurementRequests", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcurementRequests");
        }
    }
}
