using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addCustomerInfoAndType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomerInformation",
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
                    AccountStatus = table.Column<int>(nullable: true),
                    CustomerName = table.Column<string>(nullable: true),
                    CustomerAddress1 = table.Column<string>(nullable: true),
                    CustomerAddress2 = table.Column<string>(nullable: true),
                    CustomerAddress3 = table.Column<string>(nullable: true),
                    CustomerCity = table.Column<string>(nullable: true),
                    CustomerState = table.Column<string>(nullable: true),
                    CustomerZip = table.Column<string>(nullable: true),
                    CustomerCountry = table.Column<string>(nullable: true),
                    CustomerPhone = table.Column<string>(nullable: true),
                    CustomerFax = table.Column<string>(nullable: true),
                    CustomerEmail = table.Column<string>(nullable: true),
                    CustomerWebPage = table.Column<string>(nullable: true),
                    CustomerFirstName = table.Column<string>(nullable: true),
                    CustomerLastName = table.Column<string>(nullable: true),
                    CustomerSalutation = table.Column<string>(nullable: true),
                    CustomerTypeID = table.Column<int>(nullable: true),
                    TaxIDNo = table.Column<string>(nullable: true),
                    VATTaxIDNumber = table.Column<string>(nullable: true),
                    VatTaxOtherNumber = table.Column<string>(nullable: true),
                    CurrencyID = table.Column<int>(nullable: false),
                    GLSalesAccount = table.Column<int>(nullable: true),
                    TermsID = table.Column<int>(nullable: false),
                    TermsStart = table.Column<string>(nullable: true),
                    TaxGroupID = table.Column<int>(nullable: false),
                    PriceMatrix = table.Column<string>(nullable: true),
                    PriceMatrixCurrent = table.Column<string>(nullable: true),
                    CreditRating = table.Column<string>(nullable: true),
                    CreditLimit = table.Column<decimal>(nullable: false),
                    CreditComments = table.Column<string>(nullable: true),
                    PaymentDay = table.Column<string>(nullable: true),
                    ApprovalDate = table.Column<DateTime>(nullable: false),
                    CustomerSince = table.Column<DateTime>(nullable: false),
                    SendCreditMemos = table.Column<string>(nullable: true),
                    SendDebitMemos = table.Column<string>(nullable: true),
                    Statements = table.Column<string>(nullable: true),
                    StatementCycleCode = table.Column<string>(nullable: true),
                    CustomerSpecialInstructions = table.Column<string>(nullable: true),
                    CustomerShipToId = table.Column<string>(nullable: true),
                    CustomerShipForId = table.Column<string>(nullable: true),
                    ShipMethodID = table.Column<string>(nullable: true),
                    WarehouseID = table.Column<int>(nullable: false),
                    WarehouseGLAccount = table.Column<string>(nullable: true),
                    Approved = table.Column<bool>(nullable: false),
                    ApprovedBy = table.Column<string>(nullable: true),
                    ApprovedDate = table.Column<DateTime>(nullable: false),
                    ReferedBy = table.Column<string>(nullable: true),
                    ReferedDate = table.Column<DateTime>(nullable: false),
                    ReferalURL = table.Column<string>(nullable: true),
                    AccountBalance = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerInformation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomerTypes",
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
                    CustomerTypeId = table.Column<int>(nullable: false),
                    CustomerTypeDescription = table.Column<string>(nullable: true),
                    SalesControlAccount = table.Column<string>(nullable: true),
                    COSControlAccount = table.Column<string>(nullable: true),
                    DebtorsControlAccount = table.Column<string>(nullable: true),
                    CurrencyExchangeGainOrLossAccount = table.Column<string>(nullable: true),
                    DiscountsAccount = table.Column<string>(nullable: true),
                    DiscountRate = table.Column<string>(nullable: true),
                    BillingType = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerTypes", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerInformation");

            migrationBuilder.DropTable(
                name: "CustomerTypes");
        }
    }
}
