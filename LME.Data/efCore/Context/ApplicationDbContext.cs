using LME.Core.Domain.Entities;
using LME.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Reflection;

namespace LME.Data.efCore.Context
{
    /// <Note>
    /// DbSet properties are being used by generic repository
    /// </Note>
    public class ApplicationDbContext : BaseDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        #region DbSets
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeRoute> EmployeeRoutes { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<SubRoute> SubRoutes { get; set; }
        public DbSet<TripSetting> TripSettings { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<DriverAccount> DriverAccounts { get; set; }
        public DbSet<Fare> Fare { get; set; }
        public DbSet<FareCalendar> FareCalendars { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Terminal> Terminals { get; set; }
        public DbSet<VehicleTripRegistration> VehicleTripRegistrations { get; set; }
        public DbSet<VehicleModel> VehicleModels { get; set; }
        public DbSet<VehicleMake> VehicleMakes { get; set; }
        public DbSet<VehicleMileage> VehicleMileages { get; set; }
        public DbSet<ExcludedSeat> ExcludedSeats { get; set; }
        public DbSet<VehiclePart> VehicleParts { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<VehiclePartPosition> VehiclePartPositions { get; set; }
        public DbSet<SeatManagement> SeatManagements { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }
        public DbSet<WalletNumber> WalletNumbers { get; set; }
        public DbSet<JourneyManagement> JourneyManagements { get; set; }
        public DbSet<Referral> Referrals { get; set; }
        public DbSet<HireRequest> HireRequests { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<ErrorCode> ErrorCodes { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<AccountSummary> AccountSummaries { get; set; }
        public DbSet<AccountTransaction> AccountTransactions { get; set; }
        public DbSet<TripAvailability> TripAvailabilities { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<PickupPoint> PickupPoints { get; set; }
        public DbSet<Manifest> ManifestManagements { get; set; }
        public DbSet<PayStackWebhookResponse> PayStackWebhookResponses { get; set; }
        public DbSet<FranchiseUser> FranchiseUsers { get; set; }
        public DbSet<Franchize> Franchize { get; set; }
        public DbSet<PassportType> PassportType { get; set; }
        public DbSet<Franchize> Franchizee { get; set; }
        public DbSet<MtuReportModel> MTU { get; set; }
        public DbSet<MtuPhoto> MtuPhoto { get; set; }
        public DbSet<VehicleAllocationDetailModel> VehicleAllocationDetail { get; set; }
        public DbSet<HireBus> HireBuses { get; set; }
        public DbSet<HirePassenger> HirePassengers { get; set; }
        public DbSet<Agent> Agents { get; set; }
        public DbSet<AgentCommission> AgentCommissions { get; set; }
        public DbSet<AgentLocation> AgentLocations { get; set; }
        public DbSet<AgentTransaction> AgentTransactions { get; set; }
        public DbSet<AgentWallet> AgentWallets { get; set; }
        public DbSet<AgentApplicant> AgentApplicant { get; set; }
        public DbSet<Workshop> Workshop { get; set; }
        public DbSet<GeneralTransaction> GeneralTransaction { get; set; }
        public DbSet<CompanyInfo> CompanyInfo { get; set; }
        public DbSet<NextNumber> NextNumbers { get; set; }
        public DbSet<LedgerChartOfAccount> LedgerChartOfAccounts { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<ItemCategory> ItemCategories { get; set; }
        public DbSet<ItemType> ItemTypes { get; set; }
        public DbSet<Attributes> Attributes { get; set; }
        public DbSet<ItemFamily> ItemFamilies { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<WarehouseBin> WarehouseBins { get; set; }
        public DbSet<InventoryAdjustmentType> InventoryAdjustmentTypes { get; set; }
        public DbSet<WarehouseBinType> WarehouseBinTypes { get; set; }
        public DbSet<SMSProfile> SMSProfile { get; set; }
        public DbSet<AppMenuItem> AppMenuItem { get; set; }
        public DbSet<AppMenuItemAccess> AppMenuItemAccess { get; set; }
        public DbSet<VendorTypes> VendorTypes { get; set; }
        public DbSet<VendorInformation> VendorInformation { get; set; }
        public DbSet<AccountStatuses> AccountStatuses { get; set; }
        public DbSet<CustomerInformation> CustomerInformation { get; set; }
        public DbSet<CustomerTypes> CustomerTypes { get; set; }
        public DbSet<InventoryReceivedHeader> InventoryReceivedHeader { get; set; }
        public DbSet<InventoryReceivedDetail> InventoryReceivedDetail { get; set; }
        public DbSet<BrandType> BrandType { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<InventoryRequests> InventoryRequests { get; set; }
        public DbSet<Mechanic> Mechanics { get; set; }
        public DbSet<Issue> Issue { get; set; }
        public DbSet<ServiceRequest> ServiceRequest { get; set; }
        public DbSet<MaintenanceRequest> MaintenanceRequest { get; set; }

        //public DbSet<Departments> Departmennt { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<InventoryTracker> InventoryTracker { get; set; }
        public DbSet<CompanyTypes> CompanyTypes { get; set; }
        public DbSet<ProcurementRequests> ProcurementRequests { get; set; }


        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }

    /// <summary>
    /// Migration only
    /// </summary>
    public class AppDbContextMigrationFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public static readonly IConfigurationRoot ConfigBuilder = new ConfigurationBuilder()
                 .SetBasePath(AppContext.BaseDirectory)
                 .AddJsonFile("appsettings.json", false, true).Build();

        public ApplicationDbContext CreateDbContext(string[] args)
        {
            return new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
                                   .UseSqlServer(ConfigBuilder.GetConnectionString("Database"))
                                   .Options);//DefaultConnection
        }
    }
}

