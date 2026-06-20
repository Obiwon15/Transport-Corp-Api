using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class addVendorInformation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VendorInformation",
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
                    VendorName = table.Column<string>(nullable: true),
                    VendorAddress1 = table.Column<string>(nullable: true),
                    VendorAddress2 = table.Column<string>(nullable: true),
                    VendorAddress3 = table.Column<string>(nullable: true),
                    VendorCity = table.Column<string>(nullable: true),
                    VendorState = table.Column<string>(nullable: true),
                    VendorZip = table.Column<string>(nullable: true),
                    VendorCountry = table.Column<string>(nullable: true),
                    VendorPhone = table.Column<string>(nullable: true),
                    VendorFax = table.Column<string>(nullable: true),
                    VendorWebPage = table.Column<string>(nullable: true),
                    VendorTypeID = table.Column<int>(nullable: false),
                    AccountNumber = table.Column<string>(nullable: true),
                    ContactID = table.Column<string>(nullable: true),
                    WarehouseID = table.Column<int>(nullable: true),
                    CurrencyID = table.Column<string>(nullable: true),
                    TermsID = table.Column<string>(nullable: true),
                    TermsStart = table.Column<string>(nullable: true),
                    GLPurchaseAccount = table.Column<string>(nullable: true),
                    TaxIDNo = table.Column<string>(nullable: true),
                    VATTaxIDNumber = table.Column<string>(nullable: true),
                    VatTaxOtherNumber = table.Column<string>(nullable: true),
                    TaxGroupID = table.Column<string>(nullable: true),
                    CreditLimit = table.Column<string>(nullable: true),
                    AvailibleCredit = table.Column<string>(nullable: true),
                    CreditComments = table.Column<string>(nullable: true),
                    CreditRating = table.Column<string>(nullable: true),
                    ApprovalDate = table.Column<int>(nullable: false),
                    CustomerSince = table.Column<string>(nullable: true),
                    FreightPayment = table.Column<string>(nullable: true),
                    CustomerSpecialInstructions = table.Column<string>(nullable: true),
                    SpecialTerms = table.Column<string>(nullable: true),
                    ConvertedFromCustomer = table.Column<string>(nullable: true),
                    VendorRegionID = table.Column<string>(nullable: true),
                    VendorSourceID = table.Column<string>(nullable: true),
                    VendorIndustryID = table.Column<string>(nullable: true),
                    Comfirmed = table.Column<bool>(nullable: false),
                    ReferedBy = table.Column<string>(nullable: true),
                    ReferedDate = table.Column<string>(nullable: true),
                    ReferalURL = table.Column<string>(nullable: true),
                    AccountBalance = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendorInformation", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VendorInformation");
        }
    }
}
