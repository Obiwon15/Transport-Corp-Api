using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class inventry : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Attributes",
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
                    AttributeName = table.Column<string>(nullable: true),
                    AttributeDescription = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attributes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InventoryAdjustmentTypes",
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
                    AdjustmentTypeName = table.Column<string>(nullable: true),
                    AdjustmentTypeDescription = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryAdjustmentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemCategories",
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
                    ItemCategoryCode = table.Column<string>(nullable: true),
                    ItemFamilyID = table.Column<int>(nullable: false),
                    CategoryName = table.Column<string>(nullable: true),
                    CategoryDescription = table.Column<string>(nullable: true),
                    CategoryLongDescription = table.Column<string>(nullable: true),
                    CategoryPictureURL = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemFamilies",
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
                    ItemFamilyCode = table.Column<string>(nullable: true),
                    FamilyDescription = table.Column<string>(nullable: true),
                    FamilyLongDescription = table.Column<string>(nullable: true),
                    FamilyPictureURL = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemFamilies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemTypes",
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
                    ItemTypeName = table.Column<string>(nullable: true),
                    ItemTypeDescription = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LedgerChartOfAccounts",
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
                    CGLAccountNumber = table.Column<string>(nullable: true),
                    GLAccountName = table.Column<string>(nullable: true),
                    GLAccountDescription = table.Column<string>(nullable: true),
                    GLAccountUse = table.Column<string>(nullable: true),
                    GLAccountType = table.Column<string>(nullable: true),
                    GLBalanceType = table.Column<string>(nullable: true),
                    GLReportingAccount = table.Column<bool>(nullable: false),
                    CurrencyID = table.Column<string>(nullable: true),
                    CurrencyExchangeRate = table.Column<float>(nullable: false),
                    GLAccountBalance = table.Column<decimal>(nullable: false),
                    GLAccountBeginningBalance = table.Column<decimal>(nullable: false),
                    GLOtherNotes = table.Column<string>(nullable: true),
                    CashFlowType = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LedgerChartOfAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NextNumbers",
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
                    NextNumberName = table.Column<string>(nullable: true),
                    NextNumberValue = table.Column<string>(nullable: true),
                    NextNumberPrefix = table.Column<string>(nullable: true),
                    NextNumberSeparator = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NextNumbers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseBinTypes",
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
                    WarehouseBinTypeName = table.Column<string>(nullable: true),
                    WarehouseBinTypeDescription = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseBinTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Warehouses",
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
                    WarehouseCode = table.Column<string>(nullable: true),
                    WarehouseName = table.Column<string>(nullable: true),
                    WarehouseAddress1 = table.Column<string>(nullable: true),
                    WarehouseAddress2 = table.Column<string>(nullable: true),
                    WarehouseCity = table.Column<string>(nullable: true),
                    WarehouseState = table.Column<string>(nullable: true),
                    WarehouseZip = table.Column<string>(nullable: true),
                    WarehousePhone = table.Column<string>(nullable: true),
                    WarehouseFax = table.Column<string>(nullable: true),
                    WarehouseEmail = table.Column<string>(nullable: true),
                    StockControlAccount = table.Column<string>(nullable: true),
                    SalesControlAccount = table.Column<string>(nullable: true),
                    COSControlAccount = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InventoryItems",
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
                    ItemCode = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    ItemTypeId = table.Column<string>(nullable: true),
                    ItemName = table.Column<string>(nullable: true),
                    itemDescription = table.Column<string>(nullable: true),
                    ItemCategoryID = table.Column<int>(nullable: false),
                    ItemFamilyID = table.Column<string>(nullable: true),
                    PictureURL = table.Column<string>(nullable: true),
                    ItemWeight = table.Column<string>(nullable: true),
                    ItemUPCCode = table.Column<string>(nullable: true),
                    ItemColor = table.Column<string>(nullable: true),
                    ItemDefaultWarehouse = table.Column<string>(nullable: true),
                    ItemDefaultWarehouseBin = table.Column<string>(nullable: true),
                    ItemUOM = table.Column<string>(nullable: true),
                    GLItemSalesAccount = table.Column<string>(nullable: true),
                    GLItemCOGSAccount = table.Column<string>(nullable: true),
                    GLItemInventoryAccount = table.Column<string>(nullable: true),
                    Price = table.Column<decimal>(nullable: false),
                    ItemPricingCode = table.Column<string>(nullable: true),
                    VendorID = table.Column<string>(nullable: true),
                    ReOrderLevel = table.Column<float>(nullable: false),
                    ReOrderQty = table.Column<float>(nullable: false),
                    LIFO = table.Column<decimal>(nullable: false),
                    LIFOValue = table.Column<decimal>(nullable: false),
                    LIFOCost = table.Column<decimal>(nullable: false),
                    Average = table.Column<decimal>(nullable: false),
                    AverageValue = table.Column<decimal>(nullable: false),
                    AverageCost = table.Column<decimal>(nullable: false),
                    FIFOFIFOValue = table.Column<decimal>(nullable: false),
                    FIFOCost = table.Column<decimal>(nullable: false),
                    Expected = table.Column<decimal>(nullable: false),
                    ExpectedValue = table.Column<decimal>(nullable: false),
                    ExpectedCost = table.Column<decimal>(nullable: false),
                    IsSerialLotItem = table.Column<bool>(nullable: false),
                    AllowPurchaseTrans = table.Column<bool>(nullable: false),
                    AllowSalesTrans = table.Column<bool>(nullable: false),
                    AllowInventoryTrans = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryItems_ItemCategories_ItemCategoryID",
                        column: x => x.ItemCategoryID,
                        principalTable: "ItemCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseBins",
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
                    WarehouseBinIDCode = table.Column<string>(nullable: true),
                    WarehouseID = table.Column<int>(nullable: false),
                    WarehouseBinName = table.Column<string>(nullable: true),
                    WarehouseBinNumber = table.Column<string>(nullable: true),
                    WarehouseBinZone = table.Column<string>(nullable: true),
                    WarehouseBinType = table.Column<string>(nullable: true),
                    WarehouseBinLocation = table.Column<string>(nullable: true),
                    WarehouseBinLength = table.Column<string>(nullable: true),
                    WarehouseBinWidth = table.Column<string>(nullable: true),
                    WarehouseBinHeight = table.Column<string>(nullable: true),
                    WarehouseBinWeight = table.Column<long>(nullable: false),
                    MinimumQuantity = table.Column<float>(nullable: false),
                    MaximumQuantity = table.Column<float>(nullable: false),
                    OverFlowBin = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseBins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseBins_Warehouses_WarehouseID",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_ItemCategoryID",
                table: "InventoryItems",
                column: "ItemCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseBins_WarehouseID",
                table: "WarehouseBins",
                column: "WarehouseID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attributes");

            migrationBuilder.DropTable(
                name: "InventoryAdjustmentTypes");

            migrationBuilder.DropTable(
                name: "InventoryItems");

            migrationBuilder.DropTable(
                name: "ItemFamilies");

            migrationBuilder.DropTable(
                name: "ItemTypes");

            migrationBuilder.DropTable(
                name: "LedgerChartOfAccounts");

            migrationBuilder.DropTable(
                name: "NextNumbers");

            migrationBuilder.DropTable(
                name: "WarehouseBins");

            migrationBuilder.DropTable(
                name: "WarehouseBinTypes");

            migrationBuilder.DropTable(
                name: "ItemCategories");

            migrationBuilder.DropTable(
                name: "Warehouses");
        }
    }
}
