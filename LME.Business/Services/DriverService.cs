using IPagedList;
using LME.Core.Configuration;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using LME.Core.Exceptions;
using LME.Core.Utils;
using LME.Data.efCore.Context;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using LME.Data.Utils.Extensions;
using LME.Messaging.Email;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LME.Business.Services
{
    public interface IDriverService
    {
        Task<DriverDTO> GetActiveDriverByCodeAsync(string DriverCode);
        Task<DriverDTO> GetActiveDriverByVehicleAsync(string regnum);
        Task<List<DriverDTO>> GetAllAvailableDriversAsync();
        Task<List<DriverDTO>> GetAvailableDriversAsync();
        Task AddDriver(DriverDTO driver);
        Task AddCredentialForExistingDriver();
        Task<List<DriverDTO>> GetAvailableDriversForTripCountAsync();
        Task<List<JourneyManagementDTO>> GetAvailableJourneyMangementCount(string DriverCode, int StartDay, int EndDay);
        Task<DriverDTO> GetDriverByBusNumberAsync(string busNumber);
        Task<DriverDTO> GetDriverByCodeAsync(string DriverCode);
        Task<DriverDTO> GetDriverByVehicleAsync(string regnum);
        Task<IPagedList<DriverDTO>> GetDriversAsync(int pageNumber, int pageSize, string searchTerm);
        Task<DriverDTO> GetExpiredDriversLicences();
        Task<List<DriverDTO>> GetVirtualDriversAsync();
        void RemoveAssignedVehicle(string DriverCode);
        Task<Driver> FirstOrDefaultAsync(Expression<Func<Driver, bool>> filter);
        Task<bool> ExistAsync(Expression<Func<Driver, bool>> filter);
        Task<Driver> GetAsync(int id);
        Task<DriverDTO> GetDriverById(int? id);
        Task<DriverDTO> GetDriverByEmail(string email);
        Task UpdateDriver(int id, DriverDTO model);
        Task RemoveDriver(int id);
        IQueryable<Driver> GetAll();
        string GetUserId(string phoneNumber);
        IQueryable<Driver> GetExpired();
        Task<DriverDTO> GetDriverByVehicleRegNum(string regnum);
        Task<DriverDTO> GetDriverByVehicleId(string id);
        Task PayDriver(WalletTransactionDTO model);
        Task UpdateDriverWallet(string code, decimal Amount);
        Task<IPagedList<WalletTransactionDTO>> GetDriverTransaction(string code, int pageNumber, int pageSize, string search);
        Task<WalletTransactionDTO> GetDriverWalletTransactionById(Guid id);
        Task UpdateDriverWalletTransaction(Guid Id, WalletTransactionDTO model);
        Task<bool> UpdateDriverPayment(string code);
        Task RemovePayment(Guid id);
        Task<IPagedList<DriverDTO>> DriverDetails(int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<WalletTransactionDTO>> PilotApproval(TransactionStatus status, int pageNumber, int pageSize);
        Task<IEnumerable<WalletTransactionDTO>> PilotApprovalsNotification(TransactionStatus status);
        Task<List<WalletTransactionDTO>> GetPilotTransactionDetail(string code, int type);
        Task<bool> VerifyPilotTransaction(string code);
        Task<bool> VerifyAllPilotTransaction();
        Task<bool> ApprovePilotTransaction(string code);
        Task<bool> RevertToCapturedTransaction(string code);
        Task<bool> RevertToUncapturedTransaction(string code);
        Task<bool> ApproveAllPilotTransaction();
        Task<List<WalletTransactionDTO>> PilotPaySlip(SearchDTO search);
        Task<IPagedList<WalletTransactionDTO>> PilotPaySchedule(DateModel date, int pageNumber, int pageSize, string search);
        Task<decimal> GetDeductedWalletBalance(string code);
        Task<decimal> ResetWalletBalance(string code, decimal Amount);
        Task<IPagedList<WalletTransactionDTO>> PilotApprovalReport(SearchDTO date, int pageNumber, int pageSize, string search);
        Task<List<WalletTransactionDTO>> GetPilotApprovalDetails(DateTime startdate, DateTime enddate, string code);
        Task<IPagedList<WalletTransactionDTO>> GetPilotsCapturedPayment(DateModel date, int pageNumber, int pageSize, string search);
        Task<bool> DeactivateOrActiveAccount(int Id);
        Task<Dictionary<string, decimal>> GetWalletBalances(string code);
    }

    public class DriverService : IDriverService
    {
        private readonly IRepository<WalletNumber> _walletNumberRepo;
        private readonly IRepository<Driver> _driverRepo;
        private readonly IWalletService _walletSvc;
        private readonly IRepository<VehicleTripRegistration, Guid> _vehicleTripRegRepo;
        private readonly IRepository<JourneyManagement, Guid> _journeyMgtRepo;
        private readonly IServiceHelper _serviceHelper;
        private readonly IRepository<Vehicle> _vehicleRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmployeeService _empService;
        private readonly IRoleService _roleSvc;
        private readonly IRepository<WalletTransaction, Guid> _walletTransrepo;
        private readonly IRepository<GeneralTransaction, Guid> _genTransrepo;
        private readonly IRepository<Wallet> _walletRepo;
        private readonly IRepository<CompanyInfo> _CompanyInforepo;
        private readonly IMailService _mailService;
        private readonly AppConfig _appConfig;
        private readonly IUserService _userSvc;

        public DriverService(IRepository<Driver> driverRepo, IWalletService walletSvc,
            IRepository<VehicleTripRegistration, Guid> vehicleTripRegRepo, IRepository<WalletNumber> walletNumberRepo,
            IRepository<JourneyManagement, Guid> journeyMgtRepo,
            IServiceHelper serviceHelper, IUnitOfWork unitOfWork,
            IRepository<Vehicle> vehicleRepo, IRepository<WalletTransaction, Guid> walletTransrepo, IEmployeeService empService, IRoleService roleSvc, IRepository<Wallet> walletRepo,
            IRepository<GeneralTransaction, Guid> genTransrepo,
            IRepository<CompanyInfo> CompanyInforepo, IMailService mailService, IOptions<AppConfig> appConfig,
            IUserService userSvc)
        {
            _driverRepo = driverRepo;
            _walletSvc = walletSvc;
            _vehicleTripRegRepo = vehicleTripRegRepo;
            _journeyMgtRepo = journeyMgtRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _walletNumberRepo = walletNumberRepo;
            _vehicleRepo = vehicleRepo;
            _walletTransrepo = walletTransrepo;
            _empService = empService;
            _roleSvc = roleSvc;
            _walletRepo = walletRepo;
            _genTransrepo = genTransrepo;
            _CompanyInforepo = CompanyInforepo;
            _mailService = mailService;
            _appConfig = appConfig.Value;
            _userSvc = userSvc;
        }

        public IQueryable<Driver> GetAll()
        {
            return _driverRepo.GetAll();
        }

        public string GetUserId(string phoneNumber)
        {
            return _driverRepo.GetAll().Where(x => x.Phone1 == phoneNumber || x.Phone2 == phoneNumber).Select(x => x.UserId).FirstOrDefault().ToString();
        }

        public IQueryable<Driver> GetExpired()
        {
            return _driverRepo.GetAll().Where(x => x.ExpiringDate <= DateTime.Now);
        }


        public Task<IPagedList<DriverDTO>> GetDriversAsync(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {
                var drivers =
                from driver in _driverRepo.GetAll()
                join wallet in _walletSvc.GetAll() on driver.WalletId equals wallet.Id

                where string.IsNullOrWhiteSpace(searchTerm) ||
                (driver.Name.Contains(searchTerm) ||
                driver.Code.Contains(searchTerm) ||
                driver.Alias.Contains(searchTerm) ||
                driver.Phone1.Contains(searchTerm)
                )
                orderby driver.CreationTime descending

                select new DriverDTO
                {
                    DriverDetails = driver.Name + " - " + driver.Code + " ( " + driver.DriverStatus + " )",
                    Details = driver.Code + " - " + driver.Name,
                    Id = driver.Id,
                    Code = driver.Code,
                    HandoverCode = driver.HandoverCode,
                    DriverStatus = driver.DriverStatus,
                    DriverType = driver.DriverType,
                    Name = driver.Name,
                    Phone1 = driver.Phone1,
                    Phone2 = driver.Phone2,
                    Designation = driver.Designation,
                    DateOfEmployment = driver.DateOfEmployment,
                    AssignedDate = driver.AssignedDate,
                    ResidentialAddress = driver.ResidentialAddress,
                    NextOfKin = driver.NextOfKin,
                    DateCreated = driver.CreationTime,
                    Picture = driver.Picture,
                    Active = driver.Active,
                    NextOfKinNumber = driver.NextOfKinNumber,
                    BankName = driver.BankName,
                    BankAccount = driver.BankAccount,
                    DeactivationReason = driver.DeactivationReason,
                    ActivationStatusChangedByEmail = driver.ActivationStatusChangedByEmail,
                    WalletId = wallet.Id,
                    WalletBalance = wallet.Balance,
                    WalletNumber = wallet.WalletNumber,
                    NoOfTrips = driver.NoOfTrips,
                    VehicleNumber = driver.VehicleRegistrationNumber,
                    LicenseDate = driver.LicenseDate,
                    DuePeriod = driver.DuePeriod,
                    UserId = driver.UserId,
                    Alias = driver.Alias,
                    ExpiringDate = driver.ExpiringDate
                };

                return drivers.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                throw;
            }
        }



        public Task<DriverDTO> GetExpiredDriversLicences()
        {
            try
            {
                IQueryable<DriverDTO> ExpiredDriver = null;
                StringBuilder AllExpired = new StringBuilder();

                ExpiredDriver =
                from driver in _driverRepo.GetAll()

                where driver.ExpiringDate <= DateTime.Now

                select new DriverDTO
                {

                    Name = driver.Name + " - " + driver.ExpiringDate
                };


                var drivers =
                from driver in _driverRepo.GetAll()

                where driver.ExpiringDate <= DateTime.Now

                select new DriverDTO
                {
                    DriverDetails = driver.Name + " - " + driver.Code + " ( " + driver.DriverStatus + " )",
                    Details = driver.Code + " - " + driver.Name,
                    Phone1 = driver.Phone1,
                    LicenseDate = driver.LicenseDate,
                    ExpiringDate = driver.ExpiringDate
                };

                foreach (var item in ExpiredDriver)
                {
                    AllExpired.Append(item.Name);
                    AllExpired.Append("\n");
                }




                var sending = AllExpired;


                var mail = new Mail(_appConfig.AppEmail, "Libmot.com: List of Drivers with Expired Licence", _appConfig.HREMAIL)
                {

                    Body = sending.ToString()
                };

                _mailService.SendMail(mail);

                var expiredLic = drivers;
                return (Task<DriverDTO>)expiredLic;
            }
            catch (Exception ex)
            {
                var a = ex.Message;
                throw;
            }
        }


        public Task<List<DriverDTO>> GetAvailableDriversAsync()
        {
            var Drivers =
                from Driver in _driverRepo.GetAll()
                join wallet in _walletSvc.GetAll() on Driver.WalletId equals wallet.Id
                where
                    (Driver.DriverStatus == DriverStatus.Idle && Driver.Active && Driver.DriverType == DriverType.Handover)
                    || Driver.DriverType == DriverType.Virtual

                select new DriverDTO
                {
                    DriverDetails = Driver.Name + " - " + Driver.Code + " ( " + Driver.DriverStatus + " )",
                    Id = Driver.Id,
                    Code = Driver.Code,
                    HandoverCode = Driver.HandoverCode,
                    DriverStatus = Driver.DriverStatus,
                    DriverType = Driver.DriverType,
                    Name = Driver.Name,
                    Phone1 = Driver.Phone1,
                    Phone2 = Driver.Phone2,
                    Designation = Driver.Designation,
                    AssignedDate = Driver.AssignedDate,
                    ResidentialAddress = Driver.ResidentialAddress,
                    NextOfKin = Driver.NextOfKin,
                    DateCreated = Driver.CreationTime,
                    Picture = Driver.Picture,
                    Active = Driver.Active,
                    NextOfKinNumber = Driver.NextOfKinNumber,
                    BankName = Driver.BankName,
                    BankAccount = Driver.BankAccount,
                    DeactivationReason = Driver.DeactivationReason,
                    ActivationStatusChangedByEmail = Driver.ActivationStatusChangedByEmail,
                    WalletId = wallet.Id,
                    WalletBalance = wallet.Balance,
                    WalletNumber = wallet.WalletNumber,
                    MaintenanceWalletId = Driver.MaintenanceWalletId,
                    NoOfTrips = Driver.NoOfTrips,
                    VehicleNumber = Driver.VehicleRegistrationNumber,
                    DateOfEmployment = Driver.DateOfEmployment,
                    LicenseDate = Driver.LicenseDate,
                    DuePeriod = Driver.DuePeriod,
                    UserId = Driver.UserId,
                    Alias = Driver.Alias,
                    ExpiringDate = Driver.ExpiringDate
                };

            return Drivers.AsNoTracking().ToListAsync();
        }

        public Task<List<DriverDTO>> GetAllAvailableDriversAsync()
        {
            var drivers =
                from driver in _driverRepo.GetAll()
                join wallet in _walletSvc.GetAll() on driver.WalletId equals wallet.Id
                where

                    (driver.DriverStatus == DriverStatus.Idle && driver.Active)

                select new DriverDTO
                {
                    DriverDetails = driver.Name + " - " + driver.Code + " ( " + driver.DriverStatus + " )",
                    Id = driver.Id,
                    Code = driver.Code,
                    HandoverCode = driver.HandoverCode,
                    DriverStatus = driver.DriverStatus,
                    DriverType = driver.DriverType,
                    Name = driver.Name,
                    Phone1 = driver.Phone1,
                    Phone2 = driver.Phone2,
                    Designation = driver.Designation,
                    AssignedDate = driver.AssignedDate,
                    ResidentialAddress = driver.ResidentialAddress,
                    NextOfKin = driver.NextOfKin,
                    DateCreated = driver.CreationTime,
                    Picture = driver.Picture,
                    Active = driver.Active,
                    NextOfKinNumber = driver.NextOfKinNumber,
                    BankName = driver.BankName,
                    BankAccount = driver.BankAccount,
                    DeactivationReason = driver.DeactivationReason,
                    ActivationStatusChangedByEmail = driver.ActivationStatusChangedByEmail,
                    WalletId = wallet.Id,
                    WalletBalance = wallet.Balance,
                    WalletNumber = wallet.WalletNumber,
                    MaintenanceWalletId = driver.MaintenanceWalletId,
                    NoOfTrips = driver.NoOfTrips,
                    VehicleNumber = driver.VehicleRegistrationNumber,
                    DateOfEmployment = driver.DateOfEmployment,
                    LicenseDate = driver.LicenseDate,
                    DuePeriod = driver.DuePeriod,
                    UserId = driver.UserId,
                    Alias = driver.Alias,
                    ExpiringDate = driver.ExpiringDate
                };

            return drivers.AsNoTracking().ToListAsync();
        }

        public Task<List<DriverDTO>> GetAvailableDriversForTripCountAsync()
        {
            var drivers =
              from driver in _driverRepo.GetAll()
              join wallet in _walletSvc.GetAll() on driver.WalletId equals wallet.Id

              select new DriverDTO
              {
                  DriverDetails = driver.Name + " - " + driver.Code + " ( " + driver.DriverStatus + " )",
                  Id = driver.Id,
                  Code = driver.Code,
                  HandoverCode = driver.HandoverCode,
                  DriverStatus = driver.DriverStatus,
                  DriverType = driver.DriverType,
                  Name = driver.Name,
                  Phone1 = driver.Phone1,
                  Phone2 = driver.Phone2,
                  Designation = driver.Designation,
                  AssignedDate = driver.AssignedDate,
                  ResidentialAddress = driver.ResidentialAddress,
                  NextOfKin = driver.NextOfKin,
                  DateCreated = driver.CreationTime,
                  Picture = driver.Picture,
                  Active = driver.Active,
                  NextOfKinNumber = driver.NextOfKinNumber,
                  BankName = driver.BankName,
                  BankAccount = driver.BankAccount,
                  DeactivationReason = driver.DeactivationReason,
                  ActivationStatusChangedByEmail = driver.ActivationStatusChangedByEmail,
                  WalletId = wallet.Id,
                  WalletBalance = wallet.Balance,
                  WalletNumber = wallet.WalletNumber,
                  MaintenanceWalletId = driver.MaintenanceWalletId,
                  NoOfTrips = driver.NoOfTrips,
                  VehicleNumber = driver.VehicleRegistrationNumber,
                  DateOfEmployment = driver.DateOfEmployment,
                  LicenseDate = driver.LicenseDate,
                  UserId = driver.UserId,
                  Alias = driver.Alias,
                  ExpiringDate = driver.ExpiringDate
              };

            return drivers.AsNoTracking().ToListAsync();
        }

        public Task<List<JourneyManagementDTO>> GetAvailableJourneyMangementCount(string DriverCode, int StartDay, int EndDay)
        {

            var theDay = DateTime.Now.Day;
            var theMonth = DateTime.Now.Month;
            var theYear = DateTime.Now.Year;
            int newYear = DateTime.Now.Year + 1;
            int lastYear = DateTime.Now.Year - 1;
            DateTime theStartDate;
            DateTime theEndDate;
            int startMonth;
            DateTime fullEndMonth;
            DateTime fullStartMonth;
            int endMonth;

            if (theDay > EndDay)
            {
                startMonth = theMonth;
                fullEndMonth = DateTime.Now.AddMonths(1);
                endMonth = fullEndMonth.Month;
                if (theMonth == 12)
                {
                    theStartDate = new DateTime(theYear, theMonth, StartDay);
                    theEndDate = new DateTime(newYear, endMonth, EndDay);
                }
                else
                {
                    theStartDate = new DateTime(theYear, theMonth, StartDay);
                    theEndDate = new DateTime(theYear, endMonth, EndDay);

                }


            }
            else
            {

                startMonth = theMonth;
                fullStartMonth = DateTime.Now.AddMonths(-1);
                startMonth = fullStartMonth.Month;
                endMonth = theMonth;

                if (theMonth == 1)
                {
                    theStartDate = new DateTime(lastYear, startMonth, StartDay);
                    theEndDate = new DateTime(theYear, theMonth, EndDay);
                }
                else
                {
                    theStartDate = new DateTime(theYear, startMonth, StartDay);
                    theEndDate = new DateTime(theYear, theMonth, EndDay);
                }

            }

            var Drivers =
                from DriverVehicleReg in _vehicleTripRegRepo.GetAll()
                join DriverJourneyManagmnt in _journeyMgtRepo.GetAll() on DriverVehicleReg.Id equals DriverJourneyManagmnt.VehicleTripRegistrationId
                where DriverVehicleReg.DriverCode == DriverCode
                && DriverJourneyManagmnt.TripStartTime > theStartDate
                && DriverJourneyManagmnt.TripStartTime < theEndDate
                && DriverJourneyManagmnt.JourneyStatus == JourneyStatus.Received


                select new JourneyManagementDTO
                {
                    Id = DriverJourneyManagmnt.Id,
                    VehicleTripRegistrationId = DriverJourneyManagmnt.VehicleTripRegistrationId,
                    JourneyStatus = DriverJourneyManagmnt.JourneyStatus,
                    TripStartTime = DriverJourneyManagmnt.TripStartTime,
                    TripEndTime = DriverJourneyManagmnt.TripEndTime,
                    DateCreated = DriverJourneyManagmnt.CreationTime
                };


            return Drivers.AsNoTracking().ToListAsync();
        }

        public Task<DriverDTO> GetDriverByCodeAsync(string DriverCode)
        {
            var Drivers =
                from Driver in _driverRepo.GetAll()
                join wallet in _walletSvc.GetAll() on Driver.WalletId equals wallet.Id
                where Driver.Code == DriverCode

                select new DriverDTO
                {
                    DriverDetails = Driver.Name + " - " + Driver.Code + " ( " + Driver.DriverStatus + " )",
                    Id = Driver.Id,
                    Code = Driver.Code,
                    HandoverCode = Driver.HandoverCode,
                    DriverStatus = Driver.DriverStatus,
                    DriverType = Driver.DriverType,
                    Name = Driver.Name,
                    Phone1 = Driver.Phone1,
                    Phone2 = Driver.Phone2,
                    Designation = Driver.Designation,
                    AssignedDate = Driver.AssignedDate,
                    ResidentialAddress = Driver.ResidentialAddress,
                    NextOfKin = Driver.NextOfKin,
                    DateCreated = Driver.CreationTime,
                    Picture = Driver.Picture,
                    Active = Driver.Active,
                    NextOfKinNumber = Driver.NextOfKinNumber,
                    BankName = Driver.BankName,
                    BankAccount = Driver.BankAccount,
                    DeactivationReason = Driver.DeactivationReason,
                    ActivationStatusChangedByEmail = Driver.ActivationStatusChangedByEmail,
                    WalletId = wallet.Id,
                    WalletBalance = wallet.Balance,
                    WalletNumber = wallet.WalletNumber,
                    MaintenanceWalletId = Driver.MaintenanceWalletId,
                    NoOfTrips = Driver.NoOfTrips,
                    VehicleNumber = Driver.VehicleRegistrationNumber,
                    LicenseDate = Driver.LicenseDate,
                    DuePeriod = Driver.DuePeriod,
                    IsReset = wallet.IsReset,
                    LastResetDate = wallet.LastResetDate,
                    OldBalance = wallet.OldBalance,
                    UpdatedBy = wallet.UpdatedBy,
                    Balance = wallet.Balance,
                    UserId = Driver.UserId,
                    Alias = Driver.Alias,
                    ExpiringDate = Driver.ExpiringDate
                };
            return Drivers.AsNoTracking().FirstOrDefaultAsync();
        }

        public Task<DriverDTO> GetActiveDriverByCodeAsync(string DriverCode)
        {
            var Drivers =
                from Driver in _driverRepo.GetAll()
                join wallet in _walletSvc.GetAll() on Driver.WalletId equals wallet.Id
                where Driver.Code == DriverCode && Driver.Active

                select new DriverDTO
                {
                    DriverDetails = Driver.Name + " - " + Driver.Code + " ( " + Driver.DriverStatus + " )",
                    Id = Driver.Id,
                    Code = Driver.Code,
                    HandoverCode = Driver.HandoverCode,
                    DriverStatus = Driver.DriverStatus,
                    DriverType = Driver.DriverType,
                    Name = Driver.Name,
                    Phone1 = Driver.Phone1,
                    Phone2 = Driver.Phone2,
                    Designation = Driver.Designation,
                    AssignedDate = Driver.AssignedDate,
                    ResidentialAddress = Driver.ResidentialAddress,
                    NextOfKin = Driver.NextOfKin,
                    DateCreated = Driver.CreationTime,
                    Picture = Driver.Picture,
                    Active = Driver.Active,
                    NextOfKinNumber = Driver.NextOfKinNumber,
                    BankName = Driver.BankName,
                    BankAccount = Driver.BankAccount,
                    DeactivationReason = Driver.DeactivationReason,
                    ActivationStatusChangedByEmail = Driver.ActivationStatusChangedByEmail,
                    WalletId = wallet.Id,
                    WalletBalance = wallet.Balance,
                    WalletNumber = wallet.WalletNumber,
                    MaintenanceWalletId = Driver.MaintenanceWalletId,
                    NoOfTrips = Driver.NoOfTrips,
                    VehicleNumber = Driver.VehicleRegistrationNumber,
                    LicenseDate = Driver.LicenseDate,
                    DuePeriod = Driver.DuePeriod,
                    IsReset = wallet.IsReset,
                    LastResetDate = wallet.LastResetDate,
                    OldBalance = wallet.OldBalance,
                    UpdatedBy = wallet.UpdatedBy,
                    Balance = wallet.Balance,
                    UserId = Driver.UserId,
                    Alias = Driver.Alias,
                    ExpiringDate = Driver.ExpiringDate
                };

            return Drivers.AsNoTracking().FirstOrDefaultAsync();
        }

        public Task<DriverDTO> GetDriverByBusNumberAsync(string busNumber)
        {
            var Drivers =
                from Driver in _driverRepo.GetAll()
                join wallet in _walletSvc.GetAll() on Driver.WalletId equals wallet.Id
                where Driver.VehicleRegistrationNumber == busNumber


                select new DriverDTO
                {
                    DriverDetails = Driver.Name + " - " + Driver.Code + " ( " + Driver.DriverStatus + " )",
                    Id = Driver.Id,
                    Code = Driver.Code,
                    HandoverCode = Driver.HandoverCode,
                    DriverStatus = Driver.DriverStatus,
                    DriverType = Driver.DriverType,
                    Name = Driver.Name,
                    Phone1 = Driver.Phone1,
                    Phone2 = Driver.Phone2,
                    Designation = Driver.Designation,
                    AssignedDate = Driver.AssignedDate,
                    ResidentialAddress = Driver.ResidentialAddress,
                    NextOfKin = Driver.NextOfKin,
                    DateCreated = Driver.CreationTime,
                    Picture = Driver.Picture,
                    Active = Driver.Active,
                    NextOfKinNumber = Driver.NextOfKinNumber,
                    BankName = Driver.BankName,
                    BankAccount = Driver.BankAccount,
                    DeactivationReason = Driver.DeactivationReason,
                    ActivationStatusChangedByEmail = Driver.ActivationStatusChangedByEmail,
                    WalletId = wallet.Id,
                    WalletBalance = wallet.Balance,
                    WalletNumber = wallet.WalletNumber,
                    MaintenanceWalletId = Driver.MaintenanceWalletId,
                    NoOfTrips = Driver.NoOfTrips,
                    VehicleNumber = Driver.VehicleRegistrationNumber,
                    LicenseDate = Driver.LicenseDate,
                    DuePeriod = Driver.DuePeriod,
                    UserId = Driver.UserId,
                    Alias = Driver.Alias,
                    ExpiringDate = Driver.ExpiringDate
                };

            return Drivers.AsNoTracking().FirstOrDefaultAsync();
        }

        public Task<List<DriverDTO>> GetVirtualDriversAsync()
        {
            var Drivers =
                    from Driver in _driverRepo.GetAll()
                    join wallet in _walletSvc.GetAll() on Driver.WalletId equals wallet.Id
                    where Driver.DriverType == DriverType.Virtual

                    select new DriverDTO
                    {
                        DriverDetails = Driver.Name + " - " + Driver.Code + " ( " + Driver.DriverStatus + " )",
                        Id = Driver.Id,
                        Code = Driver.Code,
                        HandoverCode = Driver.HandoverCode,
                        DriverStatus = Driver.DriverStatus,
                        DriverType = Driver.DriverType,
                        Name = Driver.Name,
                        Phone1 = Driver.Phone1,
                        Phone2 = Driver.Phone2,
                        Designation = Driver.Designation,
                        AssignedDate = Driver.AssignedDate,
                        ResidentialAddress = Driver.ResidentialAddress,
                        NextOfKin = Driver.NextOfKin,
                        DateCreated = Driver.CreationTime,
                        Picture = Driver.Picture,
                        Active = Driver.Active,
                        NextOfKinNumber = Driver.NextOfKinNumber,
                        BankName = Driver.BankName,
                        BankAccount = Driver.BankAccount,
                        DeactivationReason = Driver.DeactivationReason,
                        ActivationStatusChangedByEmail = Driver.ActivationStatusChangedByEmail,
                        WalletId = wallet.Id,
                        WalletBalance = wallet.Balance,
                        WalletNumber = wallet.WalletNumber,
                        MaintenanceWalletId = Driver.MaintenanceWalletId,
                        NoOfTrips = Driver.NoOfTrips,
                        VehicleNumber = Driver.VehicleRegistrationNumber,
                        LicenseDate = Driver.LicenseDate,
                        UserId = Driver.UserId,
                        Alias = Driver.Alias,
                        ExpiringDate = Driver.ExpiringDate
                    };

            return Task.FromResult(Drivers.AsNoTracking().ToList());
        }

        public void RemoveAssignedVehicle(string DriverCode)
        {
            var Driver = _driverRepo.FirstOrDefault(c => c.Code == DriverCode);

            if (Driver == null)
                return;

            Driver.VehicleRegistrationNumber = "";
        }

        public Task<DriverDTO> GetDriverByVehicleAsync(string regnum)
        {
            var Drivers =
                from Driver in _driverRepo.GetAll()
                join wallet in _walletSvc.GetAll() on Driver.WalletId equals wallet.Id
                where Driver.VehicleRegistrationNumber == regnum && (Driver.DriverType == DriverType.Permanent || Driver.DriverType == DriverType.Owner)
                select new DriverDTO
                {
                    DriverDetails = Driver.Name + " - " + Driver.Code + " ( " + Driver.DriverStatus + " )",
                    Id = Driver.Id,
                    Code = Driver.Code,
                    HandoverCode = Driver.HandoverCode,
                    DriverStatus = Driver.DriverStatus,
                    DriverType = Driver.DriverType,
                    Name = Driver.Name,
                    Phone1 = Driver.Phone1,
                    Phone2 = Driver.Phone2,
                    Designation = Driver.Designation,
                    AssignedDate = Driver.AssignedDate,
                    ResidentialAddress = Driver.ResidentialAddress,
                    NextOfKin = Driver.NextOfKin,
                    DateCreated = Driver.CreationTime,
                    Picture = Driver.Picture,
                    Active = Driver.Active,
                    NextOfKinNumber = Driver.NextOfKinNumber,
                    BankName = Driver.BankName,
                    BankAccount = Driver.BankAccount,
                    DeactivationReason = Driver.DeactivationReason,
                    ActivationStatusChangedByEmail = Driver.ActivationStatusChangedByEmail,
                    WalletId = wallet.Id,
                    WalletBalance = wallet.Balance,
                    WalletNumber = wallet.WalletNumber,
                    MaintenanceWalletId = Driver.MaintenanceWalletId,
                    NoOfTrips = Driver.NoOfTrips,
                    VehicleNumber = Driver.VehicleRegistrationNumber,
                    LicenseDate = Driver.LicenseDate,
                    DuePeriod = Driver.DuePeriod,
                    UserId = Driver.UserId,
                    Alias = Driver.Alias,
                    ExpiringDate = Driver.ExpiringDate
                };

            return Drivers.AsNoTracking().FirstOrDefaultAsync();
        }

        public Task<DriverDTO> GetActiveDriverByVehicleAsync(string regnum)
        {
            var Drivers =
                from Driver in _driverRepo.GetAll()
                join wallet in _walletSvc.GetAll() on Driver.WalletId equals wallet.Id
                where Driver.VehicleRegistrationNumber == regnum && (Driver.DriverType == DriverType.Permanent || Driver.DriverType == DriverType.Owner) && Driver.Active

                select new DriverDTO
                {
                    DriverDetails = Driver.Name + " - " + Driver.Code + " ( " + Driver.DriverStatus + " )",
                    Id = Driver.Id,
                    Code = Driver.Code,
                    HandoverCode = Driver.HandoverCode,
                    DriverStatus = Driver.DriverStatus,
                    DriverType = Driver.DriverType,
                    Name = Driver.Name,
                    Phone1 = Driver.Phone1,
                    Phone2 = Driver.Phone2,
                    Designation = Driver.Designation,
                    AssignedDate = Driver.AssignedDate,
                    ResidentialAddress = Driver.ResidentialAddress,
                    NextOfKin = Driver.NextOfKin,
                    DateCreated = Driver.CreationTime,
                    Picture = Driver.Picture,
                    Active = Driver.Active,
                    NextOfKinNumber = Driver.NextOfKinNumber,
                    BankName = Driver.BankName,
                    BankAccount = Driver.BankAccount,
                    DeactivationReason = Driver.DeactivationReason,
                    ActivationStatusChangedByEmail = Driver.ActivationStatusChangedByEmail,
                    WalletId = wallet.Id,
                    WalletBalance = wallet.Balance,
                    WalletNumber = wallet.WalletNumber,
                    MaintenanceWalletId = Driver.MaintenanceWalletId,
                    NoOfTrips = Driver.NoOfTrips,
                    VehicleNumber = Driver.VehicleRegistrationNumber,
                    LicenseDate = Driver.LicenseDate,
                    UserId = Driver.UserId,
                    Alias = Driver.Alias,
                    ExpiringDate = Driver.ExpiringDate
                };

            return Drivers.AsNoTracking().FirstOrDefaultAsync();
        }

        public Task<Driver> FirstOrDefaultAsync(Expression<Func<Driver, bool>> filter)
        {
            return _driverRepo.FirstOrDefaultAsync(filter);
        }

        public Task<Driver> GetAsync(int id)
        {
            return _driverRepo.GetAsync(id);
        }


        public async Task<DriverDTO> GetDriverByEmail(string email)
        {
            var user = await _userSvc.FindByEmailAsync(email);
            if (user == null) { return null; }
            var driver = await (from Driver in _driverRepo.GetAll()
                                join wallet in _walletSvc.GetAll() on Driver.WalletId equals wallet.Id
                                where Driver.UserId == user.Id

                                select new DriverDTO
                                {
                                    DriverDetails = Driver.Name + " - " + Driver.Code + " ( " + Driver.DriverStatus + " )",
                                    Id = Driver.Id,
                                    Code = Driver.Code,
                                    HandoverCode = Driver.HandoverCode,
                                    DriverStatus = Driver.DriverStatus,
                                    DriverType = Driver.DriverType,
                                    Name = Driver.Name,
                                    Phone1 = Driver.Phone1,
                                    Phone2 = Driver.Phone2,
                                    Designation = Driver.Designation,
                                    AssignedDate = Driver.AssignedDate,
                                    DateOfEmployment = Driver.DateOfEmployment,
                                    ResidentialAddress = Driver.ResidentialAddress,
                                    NextOfKin = Driver.NextOfKin,
                                    DateCreated = Driver.CreationTime,
                                    Picture = Driver.Picture,
                                    Active = Driver.Active,
                                    NextOfKinNumber = Driver.NextOfKinNumber,
                                    BankName = Driver.BankName,
                                    BankAccount = Driver.BankAccount,
                                    DeactivationReason = Driver.DeactivationReason,
                                    ActivationStatusChangedByEmail = Driver.ActivationStatusChangedByEmail,
                                    WalletId = wallet.Id,
                                    WalletBalance = wallet.Balance,
                                    WalletNumber = wallet.WalletNumber,
                                    MaintenanceWalletId = Driver.MaintenanceWalletId,
                                    NoOfTrips = Driver.NoOfTrips,
                                    VehicleNumber = Driver.VehicleRegistrationNumber,
                                    LicenseDate = Driver.LicenseDate,
                                    DuePeriod = Driver.DuePeriod,
                                    UserId = Driver.UserId,
                                    Alias = Driver.Alias,
                                    ExpiringDate = Driver.ExpiringDate
                                }).FirstOrDefaultAsync();
            if (driver is null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);
            }
            return driver;
        }
        public async Task<DriverDTO> GetDriverById(int? id)
        {
            try
            {
                //get the driver details
                var drv = (from Driver in _driverRepo.GetAll() where Driver.Id == id && Driver.IsDeleted == false select Driver).FirstOrDefault();
                //return null if no such driver exist
                if (drv == null) { return null; }
                //check if the UserId given maps to a user row
                var userExist = await _userSvc.ExistAsync(x => x.Id == drv.UserId);
                //if no such user exist, create it
                if (!userExist) { AddUserCredentialForDriver((int)id); }
            }
            catch (Exception ex) { }

            var driver =
                await (from Driver in _driverRepo.GetAll()
                       join wallet in _walletSvc.GetAll() on Driver.WalletId equals wallet.Id
                       where Driver.Id == id

                       select new DriverDTO
                       {
                           DriverDetails = Driver.Name + " - " + Driver.Code + " ( " + Driver.DriverStatus + " )",
                           Id = Driver.Id,
                           Code = Driver.Code,
                           HandoverCode = Driver.HandoverCode,
                           DriverStatus = Driver.DriverStatus,
                           DriverType = Driver.DriverType,
                           Name = Driver.Name,
                           Phone1 = Driver.Phone1,
                           Phone2 = Driver.Phone2,
                           Designation = Driver.Designation,
                           AssignedDate = Driver.AssignedDate,
                           DateOfEmployment = Driver.DateOfEmployment,
                           ResidentialAddress = Driver.ResidentialAddress,
                           NextOfKin = Driver.NextOfKin,
                           DateCreated = Driver.CreationTime,
                           Picture = Driver.Picture,
                           Active = Driver.Active,
                           NextOfKinNumber = Driver.NextOfKinNumber,
                           BankName = Driver.BankName,
                           BankAccount = Driver.BankAccount,
                           DeactivationReason = Driver.DeactivationReason,
                           ActivationStatusChangedByEmail = Driver.ActivationStatusChangedByEmail,
                           WalletId = wallet.Id,
                           WalletBalance = wallet.Balance,
                           WalletNumber = wallet.WalletNumber,
                           MaintenanceWalletId = Driver.MaintenanceWalletId,
                           NoOfTrips = Driver.NoOfTrips,
                           VehicleNumber = Driver.VehicleRegistrationNumber,
                           LicenseDate = Driver.LicenseDate,
                           DuePeriod = Driver.DuePeriod,
                           UserId = Driver.UserId,
                           Email = _userSvc.FindFirstAsync(x => x.Id == (int)Driver.UserId).Result.Email,
                           Alias = Driver.Alias,
                           ExpiringDate = Driver.ExpiringDate
                       }).FirstOrDefaultAsync();

            if (driver is null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);
            }

            return driver;
        }



        public async Task UpdateDriver(int driverId, DriverDTO driverDto)
        {
            var driver = await GetAsync(driverId);

            if (driver == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);
            }

            try
            {
                //might be cases where the driver does not have user credential
                //var user = await _userSvc.FindByEmailAsync(driverDto.Email);
                var user = await _userSvc.FindFirstAsync(x => x.Id == driver.UserId);
                if (user.Email != driverDto.Email)
                {
                    user.UserName = driverDto.Email;
                    user.NormalizedUserName = driverDto.Email;
                    user.Email = driverDto.Email;
                    user.NormalizedEmail = driverDto.Email;
                    await _userSvc.UpdateAsync(user);
                    await _unitOfWork.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {/*still continue should an error occur while saving the email*/}

            driver.Code = driverDto.Code;
            driver.DriverType = driverDto.DriverType;
            driver.HandoverCode = driverDto.HandoverCode;
            driver.Name = driverDto.Name;
            driver.Phone1 = driverDto.Phone1;
            driver.Phone2 = driverDto.Phone2;
            driver.ResidentialAddress = driverDto.ResidentialAddress;
            driver.NextOfKin = driverDto.NextOfKin;
            driver.NextOfKinNumber = driverDto.NextOfKinNumber;
            driver.BankName = driverDto.BankName;
            driver.BankAccount = driverDto.BankAccount;
            driver.DateOfEmployment = driverDto.DateOfEmployment;
            driver.LicenseDate = driverDto.LicenseDate;
            driver.DuePeriod = driverDto.DuePeriod;
            driver.ExpiringDate = driverDto.ExpiringDate;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoveDriver(int id)
        {
            var driver = await GetAsync(id);

            if (driver is null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);
            }

            driver.IsDeleted = true;
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AddDriver(DriverDTO driver)
        {
            if (driver == null)
            {
                throw await _serviceHelper.GetExceptionAsync("Invalid parameter");
            }

            driver.Code = driver.Code?.Trim();

            if (await _driverRepo.ExistAsync(v => v.Code == driver.Code))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_EXIST);
            }
            try
            {
                _unitOfWork.BeginTransaction();
                var user = new User
                {
                    FirstName = driver.Name,
                    Email = driver.Email,
                    PhoneNumber = driver.Phone1,
                    Address = driver.ResidentialAddress,
                    NextOfKinName = driver.NextOfKin,
                    NextOfKinPhone = driver.NextOfKinNumber,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    UserName = driver.Email,
                    ReferralCode = CommonHelper.GenereateRandonAlphaNumeric()
                };
                var creationStatus = await _userSvc.CreateAsync(user, "123456");

                if (creationStatus.Succeeded)
                {
                    var walletNumber = await _walletSvc.GenerateNextValidWalletNumber();

                    _walletNumberRepo.Insert(walletNumber);

                    var wallet = new Wallet
                    {
                        WalletNumber = walletNumber.WalletPan,
                        CreatorUserId = _serviceHelper.GetCurrentUserId(),
                        Balance = 0.00M,
                        UserType = UserType.Pilot.ToString()
                    };

                    _walletSvc.Add(wallet);

                    var PersistedUser = await _userSvc.FindByEmailAsync(user.Email);

                    _driverRepo.Insert(new Driver
                    {
                        Code = driver.Code,
                        CreatorUserId = _serviceHelper.GetCurrentUserId(),
                        DriverStatus = driver.DriverStatus,
                        DriverType = driver.DriverType,
                        HandoverCode = driver.HandoverCode,
                        Name = driver.Name,
                        Phone1 = driver.Phone1,
                        Phone2 = driver.Phone2,
                        Designation = driver.Designation,
                        AssignedDate = driver.AssignedDate,
                        ResidentialAddress = driver.ResidentialAddress,
                        NextOfKin = driver.NextOfKin,
                        Picture = driver.Picture,
                        Active = true,
                        NextOfKinNumber = driver.NextOfKinNumber,
                        BankName = driver.BankName,
                        BankAccount = driver.BankAccount,
                        DeactivationReason = driver.DeactivationReason,
                        WalletId = wallet.Id,
                        NoOfTrips = 0,
                        DateOfEmployment = driver.DateOfEmployment,
                        LicenseDate = driver.LicenseDate,
                        DuePeriod = driver.DuePeriod,
                        LastModificationTime = DateTime.Now,
                        LastModifierUserId = _serviceHelper.GetCurrentUserId(),
                        CreationTime = DateTime.Now,
                        UserId = PersistedUser.Id,
                        Alias = driver.Alias,
                        ExpiringDate = driver.ExpiringDate
                    });

                    await _unitOfWork.SaveChangesAsync();
                }
                else
                {
                    _unitOfWork.Rollback();

                    throw await _serviceHelper.GetExceptionAsync(creationStatus.Errors.FirstOrDefault()?.Description);
                }
                _unitOfWork.Commit();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                throw;
            }
        }
        public async Task<User> AddUserCredentialForDriver(int driverId)
        {
            try
            {
                var driver = (from d in _driverRepo.GetAll() where d.Id == driverId select d).FirstOrDefault();
                var user = new User
                {
                    FirstName = driver.Name,
                    Email = $"{driver.Code?.Replace(" ", "01")}@libmot.com",
                    PhoneNumber = driver.Phone1,
                    Address = driver.ResidentialAddress,
                    NextOfKinName = driver.NextOfKin,
                    NextOfKinPhone = driver.NextOfKinNumber,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    UserName = $"{driver.Code?.Replace(" ", "")}@libmot.com",
                    ReferralCode = CommonHelper.GenereateRandonAlphaNumeric()
                };
                var creationStatus = _userSvc.CreateAsync(user, "123456").Result;

                if (creationStatus.Succeeded)
                {
                    var PersistedUser = _userSvc.FindByEmailAsync(user.Email).Result;
                    driver.UserId = PersistedUser.Id;
                    _unitOfWork.SaveChangesAsync();
                    return PersistedUser;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex) { return null; }
        }
        public async Task AddCredentialForExistingDriver()
        {
            try
            {
                var existingDrivers = (from d in _driverRepo.GetAll() where d.UserId == null select d).ToList();

                foreach (var driver in existingDrivers)
                {
                    var user = new User
                    {
                        FirstName = driver.Name,
                        Email = $"{driver.Code?.Replace(" ", "")}@libmot.com",
                        PhoneNumber = driver.Phone1,
                        Address = driver.ResidentialAddress,
                        NextOfKinName = driver.NextOfKin,
                        NextOfKinPhone = driver.NextOfKinNumber,
                        EmailConfirmed = true,
                        PhoneNumberConfirmed = true,
                        UserName = $"{driver.Code?.Replace(" ", "")}@libmot.com",
                        ReferralCode = CommonHelper.GenereateRandonAlphaNumeric()
                    };
                    var creationStatus = _userSvc.CreateAsync(user, "123456").Result;

                    if (creationStatus.Succeeded)
                    {
                        var PersistedUser = _userSvc.FindByEmailAsync(user.Email).Result;
                        driver.UserId = PersistedUser.Id;
                        _unitOfWork.SaveChangesAsync();
                    }
                    else
                    {
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        public Task<DriverDTO> GetDriverByVehicleRegNum(string regnum)
        {
            var drivers =
                from driver in _driverRepo.GetAll()
                join wallet in _walletSvc.GetAll() on driver.WalletId equals wallet.Id
                where driver.VehicleRegistrationNumber == regnum && (driver.DriverType == DriverType.Permanent || driver.DriverType == DriverType.Owner) && driver.Active

                select new DriverDTO
                {
                    DriverDetails = driver.Name + " - " + driver.Code + " ( " + driver.DriverStatus + " )",
                    Id = driver.Id,
                    Code = driver.Code,
                    HandoverCode = driver.HandoverCode,
                    DriverStatus = driver.DriverStatus,
                    DriverType = driver.DriverType,
                    Name = driver.Name,
                    Phone1 = driver.Phone1,
                    Phone2 = driver.Phone2,
                    Designation = driver.Designation,
                    AssignedDate = driver.AssignedDate,
                    ResidentialAddress = driver.ResidentialAddress,
                    NextOfKin = driver.NextOfKin,
                    DateCreated = driver.CreationTime,
                    Active = driver.Active,
                    NextOfKinNumber = driver.NextOfKinNumber,
                    BankName = driver.BankName,
                    BankAccount = driver.BankAccount,
                    DeactivationReason = driver.DeactivationReason,
                    ActivationStatusChangedByEmail = driver.ActivationStatusChangedByEmail,
                    WalletId = wallet.Id,
                    WalletBalance = wallet.Balance,
                    WalletNumber = wallet.WalletNumber,
                    MaintenanceWalletId = driver.MaintenanceWalletId,
                    NoOfTrips = driver.NoOfTrips,
                    VehicleNumber = driver.VehicleRegistrationNumber,
                    LicenseDate = driver.LicenseDate,
                    DuePeriod = driver.DuePeriod,
                    UserId = driver.UserId,
                    Alias = driver.Alias,
                    ExpiringDate = driver.ExpiringDate
                };

            return drivers.AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<bool> ExistAsync(Expression<Func<Driver, bool>> filter)
        {
            return await _driverRepo.ExistAsync(filter);
        }

        public Task<DriverDTO> GetDriverByVehicleId(string id)
        {
            var vehicles = from vehicle in _vehicleRepo.GetAll()
                           join driver in _driverRepo.GetAll() on vehicle.DriverId equals driver.Id
                           where vehicle.RegistrationNumber == id

                           select new DriverDTO
                           {
                               Id = vehicle.Id,
                               Code = driver.Code,
                               Name = driver.Name,
                               Picture = driver.Picture
                           };

            return vehicles.AsNoTracking().FirstOrDefaultAsync();
        }


        public async Task PayDriver(WalletTransactionDTO model)
        {
            {
                if (model.TransactionDate == DateTime.MinValue)
                { model.TransactionDate = DateTime.Now; }
                else
                { model.TransactionDate = model.TransactionDate; }
                //Get driver and wallet details by Id 
                var driver = await GetDriverById(model.DriverId);
                var getTransactedBy = await _empService.GetEmployeesByemailAsync(_serviceHelper.GetCurrentUserEmail());
                _walletTransrepo.Insert(new WalletTransaction
                {
                    TransactionType = model.TransactionType,
                    CreatorUserId = _serviceHelper.GetCurrentUserId(),
                    TransactionAmount = model.TransactionAmount,
                    TransDescription = model.TransDescription,
                    TransactionDate = model.TransactionDate,
                    WalletId = driver.WalletId,
                    PayTypeDiscription = model.PayTypeDiscription,
                    TransactedBy = "" + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + ""
                });
                await _unitOfWork.SaveChangesAsync();

                // var wallet = _walletSvc.GetAsync(driver.WalletId);
                // wallet.Result.Balance = wallet.Result.Balance - model.TransactionAmount;
                //await _unitOfWork.SaveChangesAsync();
            }

            //else
            //{
            //    var driver = await GetDriverById(model.DriverId);
            //    _walletTransrepo.Insert(new WalletTransaction
            //    {
            //        TransactionType = model.TransactionType,
            //        CreatorUserId = _serviceHelper.GetCurrentUserId(),
            //        TransactionAmount = model.TransactionAmount,
            //        TransDescription = model.TransDescription,
            //        TransactionDate = DateTime.Now,
            //        WalletId = driver.WalletId,
            //        PayTypeDiscription = model.PayTypeDiscription
            //    });

            //    await _unitOfWork.SaveChangesAsync();
            //    var wallet = _walletSvc.GetAsync(driver.WalletId);
            //    wallet.Result.Balance = wallet.Result.Balance - model.TransactionAmount;

            //    await _unitOfWork.SaveChangesAsync();
            //}
        }

        public async Task UpdateDriverWallet(string code, decimal Amount)
        {
            try
            {
                var driver = await GetDriverByCodeAsync(code);
                var pilotPayRollDate = _CompanyInforepo.GetAll().FirstOrDefault().PilotPayrollDate;
                //basically, check if the driver(pilot) has in the wallet-transaction table a row that has transaction type wallet update and it's payment month-year is the set month-year in the company info
                var driverWalletTransactionUpdate = _walletTransrepo.GetAll().Where(
                    wt => wt.WalletId == driver.WalletId &&
                    wt.TransactionType == TransactionType.WalletUpdate &&
                    wt.PayTypeDiscription == PayTypeDescription.WalletUpdate &&
                    wt.TransactionDate.Month == pilotPayRollDate.Month &&
                    wt.TransactionDate.Year == pilotPayRollDate.Year
                    ).ToList()?.FirstOrDefault();
                int currentUserId = (int)_serviceHelper.GetCurrentUserId();
                if (driverWalletTransactionUpdate != null)
                {
                    //get the driver's wallet
                    var wallet = await _walletSvc.GetAsync(driver.WalletId);
                    var BalAfterWalletUpdate = wallet.Balance + Amount;
                    if (wallet.Balance >= 0)
                    {
                        //reverse the previous wallet update 
                        wallet.Balance = wallet.Balance - driverWalletTransactionUpdate.TransactionAmount;
                    }

                    //then update the walletTransaction TransactionAmount to the new update
                    driverWalletTransactionUpdate.TransactionAmount = Amount;
                    driverWalletTransactionUpdate.LastModificationTime = DateTime.Now;
                    driverWalletTransactionUpdate.LastModifierUserId = currentUserId;
                    await _unitOfWork.SaveChangesAsync();

                    // keep track of current wallet balance
                    var Currentwalletbal = wallet.Balance;
                    wallet.OldBalance = Currentwalletbal;

                    //...and then the wallet to it new balance
                    if (wallet.Balance >= 0)
                    {
                        wallet.Balance = wallet.Balance + Amount;
                    }

                    wallet.LastModificationTime = DateTime.Now;
                    wallet.LastModifierUserId = currentUserId;

                    await _unitOfWork.SaveChangesAsync();
                }
                else
                {
                    var getTransactedBy = await _empService.GetEmployeesByemailAsync(_serviceHelper.GetCurrentUserEmail());
                    _walletTransrepo.Insert(new WalletTransaction
                    {
                        TransactionType = TransactionType.WalletUpdate,
                        CreatorUserId = _serviceHelper.GetCurrentUserId(),
                        TransactionAmount = Amount,
                        TransDescription = "Pilot Wallet Updated by: " + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + " ",
                        TransactionDate = pilotPayRollDate,
                        WalletId = driver.WalletId,
                        PayTypeDiscription = Core.Domain.Entities.Enums.PayTypeDescription.WalletUpdate,
                        IsSum = true,
                        TransactedBy = "" + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + "",
                        LastModificationTime = DateTime.Now,
                        LastModifierUserId = currentUserId
                    });
                    await _unitOfWork.SaveChangesAsync();

                    var wallet = await _walletSvc.GetAsync(driver.WalletId);


                    if (wallet.Balance >= 0)
                    {
                        wallet.Balance = wallet.Balance + Amount;
                    }
                    wallet.LastModificationTime = DateTime.Now;
                    wallet.LastModifierUserId = currentUserId;
                    await _unitOfWork.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<IPagedList<WalletTransactionDTO>> GetDriverTransaction(string code, int pageNumber, int pageSize, string search)
        {
            var trans = from tran in _walletTransrepo.GetAll()
                        join drv in _driverRepo.GetAll() on tran.WalletId equals drv.WalletId
                        where drv.Code == code && tran.IsCaptured == false && tran.IsVerified == false && tran.IsApproved == false
                        orderby tran.CreationTime descending


                        select new WalletTransactionDTO
                        {
                            Id = tran.Id,
                            TransactionType = tran.TransactionType,
                            TransactionAmount = tran.TransactionAmount,
                            TransDescription = tran.TransDescription,
                            TransactionDate = tran.TransactionDate,
                            DriverName = drv.Name,
                            PayTypeDiscription = tran.PayTypeDiscription,
                            PayTypeDes = tran.PayTypeDiscription.ToString(),
                            TransType = tran.TransactionType.ToString(),
                            TransactedBy = tran.TransactedBy,
                            IsSum = tran.IsSum,
                            IsCaptured = tran.IsCaptured,
                            CreationTime = tran.CreationTime

                        };
            return trans.ToPagedList(pageNumber, pageSize);
        }

        public async Task<WalletTransactionDTO> GetDriverWalletTransactionById(Guid id)
        {
            var wallets = await (from wallet in _walletTransrepo.GetAll().Where(x => x.Id == id)

                                 select new WalletTransactionDTO
                                 {
                                     Id = wallet.Id,
                                     WalletId = wallet.WalletId,
                                     TransactionAmount = wallet.TransactionAmount,
                                     TransactionDate = wallet.TransactionDate,
                                     TransactionSourceId = wallet.TransactionSourceId,
                                     TransactionType = wallet.TransactionType,
                                     PayTypeDiscription = wallet.PayTypeDiscription,
                                     TransactedBy = wallet.TransactedBy,
                                     TransDescription = wallet.TransDescription,
                                     CreationTime = wallet.CreationTime
                                 }).FirstOrDefaultAsync();

            if (wallets is null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);
            }

            return wallets;
        }
        public async Task UpdateDriverWalletTransaction(Guid Id, WalletTransactionDTO model)
        {
            var driver = _walletTransrepo.GetAll().Where(x => x.Id == Id).FirstOrDefault();

            var pilotpayrolldate = _CompanyInforepo.GetAll().FirstOrDefault().PilotPayrollDate;

            if (driver == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);
            }



            driver.Id = model.Id;
            driver.TransactionType = model.TransactionType;
            driver.PayTypeDiscription = model.PayTypeDiscription;
            driver.TransactionAmount = model.TransactionAmount;
            driver.TransactionDate = pilotpayrolldate;
            driver.TransactedBy = model.TransactedBy;
            driver.TransDescription = model.TransDescription;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> UpdateDriverPayment(string code)
        {
            var driver = await GetDriverByCodeAsync(code);

            var pilotpayrolldate = _CompanyInforepo.GetAll().FirstOrDefault().PilotPayrollDate;
            // check if general transaction exists  for debit or credit for pilot that payroll month 
            var genTrans = (from p in _genTransrepo.GetAll()
                            where p.IsActive == true && p.IsDeleted == false
                            && p.TransactionDate.Month == pilotpayrolldate.Month
                            && p.TransactionDate.Year == pilotpayrolldate.Year
                            select new GeneralTransactionDTO
                            {
                                PayType = p.PayTypeDiscription.ToString(),
                                PayTypeDiscription = p.PayTypeDiscription,
                                Id = p.Id,
                                CreationTime = p.CreationTime,
                                CreatorUserId = p.CreatorUserId,
                                IsActive = p.IsActive,
                                TransactedBy = p.TransactedBy,
                                TransactionAmount = p.TransactionAmount,
                                TransactionDate = p.TransactionDate,
                                TransactionType = p.TransactionType,
                                TransType = p.TransactionType.ToString(),
                                TransDescription = p.TransDescription
                            }).ToList();

            foreach (var l in genTrans)
            {
                //if exist already, insert each debit/credit for each driver 
                var check = await _walletTransrepo.GetAll()
                    .Where(c =>
                     c.WalletId == driver.WalletId
                    && c.PayTypeDiscription == l.PayTypeDiscription
                    //&& c.TransactionAmount == l.TransactionAmount
                    && c.TransactionType == l.TransactionType
                    && c.TransactionDate.Month == l.TransactionDate.Month
                    && c.TransactionDate.Year == l.TransactionDate.Year
                    )
                    .FirstOrDefaultAsync();
                if (check == null)
                {

                    //var xxx = _walletTransrepo.FirstOrDefault(x => x.CreationTime.Month == pilotpayrolldate.Month);
                    //if (xxx != null) { break;} else { }

                    //insert into driver transaction
                    _walletTransrepo.Insert(new WalletTransaction
                    {
                        TransactionType = l.TransactionType,
                        CreatorUserId = l.CreatorUserId,
                        TransactionAmount = l.TransactionAmount,
                        TransDescription = l.TransDescription,
                        TransactionDate = pilotpayrolldate,
                        WalletId = driver.WalletId,
                        PayTypeDiscription = l.PayTypeDiscription,
                        TransactedBy = l.TransactedBy
                    });
                    await _unitOfWork.SaveChangesAsync();


                }
                else
                {

                }
            }
            var getTransactedBy = await _empService.GetEmployeesByemailAsync(_serviceHelper.GetCurrentUserEmail());

            //var sum = _walletTransrepo.GetAll()
            //    .Where(x => x.IsSum == false && x.WalletId == driver.WalletId && x.PayTypeDiscription != PayTypeDescription.WalletUpdate)
            //    .GroupBy(i => i.TransactionAmount)
            //    .Select(x => x.Sum(i => i.TransactionAmount));

            //var wallet = await _walletSvc.GetAsync(driver.WalletId);

            //wallet.Result.Balance = wallet.Result.Balance - sum.Sum();
            await _unitOfWork.SaveChangesAsync();

            var deductedBalance = await GetDeductedWalletBalance(code);

            // ---------------------------------------------------------------------


            if (deductedBalance > 0)
            {
                var drivera = await GetDriverByCodeAsync(code);
                var pilotPayRollDate = _CompanyInforepo.GetAll().FirstOrDefault().PilotPayrollDate;
                int currentUserId = (int)_serviceHelper.GetCurrentUserId();
                //basically, check if the driver(pilot) has in the wallet-transaction table a row that has transaction type wallet update and it's payment month-year is the set month-year in the company info
                var driverWalletTransactionUpdate = _walletTransrepo.GetAll().Where(
                    wt => wt.WalletId == drivera.WalletId
                    ).FirstOrDefault();

                var driverb = _walletTransrepo.GetAll().Where(x => x.Id == driverWalletTransactionUpdate.Id).FirstOrDefault();

                var sumCreditid = (from p in _walletTransrepo.GetAll()
                                   join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                                   where d.Code == code && p.TransactionType == TransactionType.Credit && p.IsSum == false && p.IsCaptured == false
                                   && p.IsApproved == false && p.IsVerified == false && p.IsDeleted == false && p.TransactionDate == pilotPayRollDate
                                   select p.TransactionAmount).Sum();
                var SalaryInserted = (from p in _walletTransrepo.GetAll()
                                      join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                                      where d.Code == code && p.TransactionType == TransactionType.Credit && p.PayTypeDiscription == PayTypeDescription.SalaryPayment
                                      && p.IsApproved == false && p.TransactionDate == pilotPayRollDate
                                      select p.TransactionAmount).Sum();

                // Get Credit Amount by substracting already captured Bonus and Arrears  
                var sumAddPay = (from p in _walletTransrepo.GetAll()
                                 join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                                 where d.Code == code && (p.PayTypeDiscription == PayTypeDescription.Arrears || p.PayTypeDiscription == PayTypeDescription.Bonus) && p.IsApproved == false
                                 //&& p.IsSum == false && p.IsCaptured == false  && p.IsVerified == false 
                                 && p.IsDeleted == false
                                 select p.TransactionAmount).Sum();

                var TranAmt = deductedBalance - sumAddPay;
                //await _walletTransrepo.DeleteAsync(_walletTransrepo.FirstOrDefault(x => x.Id ==  Guid.Parse()));

                //var getTransactedBy = await _empService.GetEmployeesByemailAsync(_serviceHelper.GetCurrentUserEmail());

                if (SalaryInserted == 0)
                {
                    if (sumCreditid == 0 && TranAmt != 0)
                    {
                        _walletTransrepo.Insert(new WalletTransaction
                        {
                            TransactionType = TransactionType.Credit,
                            CreatorUserId = _serviceHelper.GetCurrentUserId(),
                            TransactionAmount = TranAmt,
                            TransDescription = "Salary Payment Updated by: " + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + " ",
                            TransactionDate = pilotPayRollDate,
                            WalletId = driverb.WalletId,
                            PayTypeDiscription = Core.Domain.Entities.Enums.PayTypeDescription.SalaryPayment,
                            TransactedBy = "" + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + "",
                            LastModificationTime = DateTime.Now,
                            LastModifierUserId = currentUserId
                        });
                    }
                }
                else
                {
                    var PilotCreditDetail = _walletTransrepo.GetAll().Where(x => x.WalletId == driverWalletTransactionUpdate.WalletId && x.TransactionType == TransactionType.Credit && (x.PayTypeDiscription == PayTypeDescription.SalaryPayment) && x.TransactionDate.Month == pilotPayRollDate.Month && x.TransactionDate.Year == pilotPayRollDate.Year).FirstOrDefault();
                    PilotCreditDetail.TransactionAmount = TranAmt;
                    PilotCreditDetail.LastModificationTime = DateTime.Now;
                    PilotCreditDetail.LastModifierUserId = currentUserId;
                    PilotCreditDetail.CreatorUserId = _serviceHelper.GetCurrentUserId();
                    PilotCreditDetail.TransDescription = "Salary Payment Updated by: " + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + " ";

                }



                await _unitOfWork.SaveChangesAsync();
            }


            // --------------------------------------------------------------------------------------------


            var trans = _walletTransrepo.GetAll()
                .Where(x => x.IsSum == false && x.WalletId == driver.WalletId && x.IsCaptured == false
                && x.PayTypeDiscription != PayTypeDescription.WalletUpdate && x.PayTypeDiscription != PayTypeDescription.WalletDeduction).ToList();

            if (trans.Count != 0)
            {
                foreach (var item in trans)
                {

                    item.IsCaptured = true;
                    await _unitOfWork.SaveChangesAsync();
                }
            }
            return true;
        }

        //Removing Payment
        public async Task RemovePayment(Guid Id)
        {
            var payment = _walletTransrepo.Get(Id);

            if (payment == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.PAYMENT_NOT_EXIST);
            }

            _walletTransrepo.Delete(payment);

            await _unitOfWork.SaveChangesAsync();
        }

        public Task<IPagedList<DriverDTO>> DriverDetails(int pageNumber, int pageSize, string searchTerm)
        {
            var driverDetails = from driver in _driverRepo.GetAll()
                                join veh in _vehicleRepo.GetAll() on driver.Id equals veh.DriverId

                                where string.IsNullOrWhiteSpace(searchTerm)
                                || veh.RegistrationNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                                || veh.Status.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                                || driver.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                                || driver.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)

                                select new DriverDTO
                                {
                                    DriverDetails = driver.Name + " - " + driver.Code + " ( " + driver.DriverStatus + " )",
                                    Id = driver.Id,
                                    VehId = veh.Id,
                                    Code = driver.Code,
                                    HandoverCode = driver.HandoverCode,
                                    DriverStatus = driver.DriverStatus,
                                    DriverType = driver.DriverType,
                                    Name = driver.Name,
                                    Phone1 = driver.Phone1,
                                    Phone2 = driver.Phone2,
                                    Designation = driver.Designation,
                                    AssignedDate = driver.AssignedDate,
                                    ResidentialAddress = driver.ResidentialAddress,
                                    NextOfKin = driver.NextOfKin,
                                    DateCreated = driver.CreationTime,
                                    Active = driver.Active,
                                    NextOfKinNumber = driver.NextOfKinNumber,
                                    BankName = driver.BankName,
                                    BankAccount = driver.BankAccount,
                                    DeactivationReason = driver.DeactivationReason,
                                    ActivationStatusChangedByEmail = driver.ActivationStatusChangedByEmail,
                                    MaintenanceWalletId = driver.MaintenanceWalletId,
                                    NoOfTrips = driver.NoOfTrips,
                                    VehicleNumber = veh.RegistrationNumber,
                                    LicenseDate = driver.LicenseDate,
                                    DuePeriod = driver.DuePeriod,
                                    ExpiredLicenseDate = driver.LicenseDate.GetValueOrDefault().AddYears(driver.DuePeriod.GetValueOrDefault()),
                                    VehicleLicenseDate = veh.LicenseDate,
                                    VehicleExpiredLicenseDate = veh.LicenseDate.GetValueOrDefault().AddYears(1),
                                    VehicleInsuranceDate = veh.InsuranceDate,
                                    UserId = driver.UserId,
                                    Alias = driver.Alias,
                                    ExpiringDate = driver.ExpiringDate
                                };
            return driverDetails.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<WalletTransactionDTO>> PilotApproval(TransactionStatus status, int pageNumber, int pageSize)
        {
            //sending...
            try
            {
                var currentLogInUser = _serviceHelper.GetCurrentUserEmail();
                //get user by email and EmployeeId
                var employee = await _empService.GetEmployeesByemailAsync(currentLogInUser);
                var userid = _empService.GetEmployee(employee.Id);
                var rolename = userid.Result.RoleName;
                var claim = await _roleSvc.GetClaimsAsync(rolename);

                var firstClaim = claim.FirstOrDefault();

                //var ifs = claim.Where(s => s.Value.Contains("verifypilotsalary") || s.Value.Contains("approvepilotsalary"));
                var ifs = claim.Where(s => s.Value.Contains("approvepilotsalary"));
                var ifsVr = claim.Where(s => s.Value.Contains("verifypilotsalary"));
                if (ifs.Count() == 1)
                {
                    var approvepilot = await _unitOfWork
                        .GetDbContext<ApplicationDbContext>()
                        .Database.ExecuteSqlToObject<WalletTransactionDTO>(@"Exec Sp_PilotPaymentApproval", status);

                    await _unitOfWork.SaveChangesAsync();

                    return approvepilot.ToPagedList(pageNumber, pageSize);
                }
                else if (ifsVr.Count() == 1)
                {
                    var approvepilot = await _unitOfWork
                        .GetDbContext<ApplicationDbContext>()
                        .Database.ExecuteSqlToObject<WalletTransactionDTO>(@"Exec Sp_VerifyPilotPayment", status);

                    await _unitOfWork.SaveChangesAsync();

                    return approvepilot.ToPagedList(pageNumber, pageSize);
                }
                else if (rolename == "HR" && status == TransactionStatus.Captured)
                {

                    var approvepilot = await _unitOfWork
                        .GetDbContext<ApplicationDbContext>()
                        .Database.ExecuteSqlToObject<WalletTransactionDTO>(@"Exec Sp_PilotSendForApproval", status);

                    await _unitOfWork.SaveChangesAsync();

                    return approvepilot.ToPagedList(pageNumber, pageSize);
                }
                else
                {
                    status = TransactionStatus.Captured;
                    //status = TransactionStatus.Others;
                    var approvepilot = await _unitOfWork
                        .GetDbContext<ApplicationDbContext>()
                     //.Database.ExecuteSqlToObject<WalletTransactionDTO>(@"Exec Sp_VerifyPilotPayment", status);
                     .Database.ExecuteSqlToObject<WalletTransactionDTO>(@"Exec Sp_PilotSendForApproval", status);

                    await _unitOfWork.SaveChangesAsync();

                    return approvepilot.ToPagedList(pageNumber, pageSize);
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<IEnumerable<WalletTransactionDTO>> PilotApprovalsNotification(TransactionStatus status)
        {
            try
            {
                var currentLogInUser = _serviceHelper.GetCurrentUserEmail();
                //get user by email and EmployeeId
                var employee = await _empService.GetEmployeesByemailAsync(currentLogInUser);
                var userid = _empService.GetEmployee(employee.Id);
                var rolename = userid.Result.RoleName;
                var claim = await _roleSvc.GetClaimsAsync(rolename);

                var firstClaim = claim.FirstOrDefault();

                //var ifs = claim.Where(s => s.Value.Contains("verifypilotsalary") || s.Value.Contains("approvepilotsalary"));
                var ifs = claim.Where(s => s.Value.Contains("approvepilotsalary"));
                var ifsVr = claim.Where(s => s.Value.Contains("verifypilotsalary"));

                var approvepilot = await _unitOfWork
                    .GetDbContext<ApplicationDbContext>()
                    .Database.ExecuteSqlToObject<WalletTransactionDTO>(@"Exec Sp_PilotSendForApproval", status);

                await _unitOfWork.SaveChangesAsync();

                return approvepilot;
            }
            catch (Exception ex)
            {
                var excep = ex.Message;
                return null;
            }
        }

        public async Task<List<WalletTransactionDTO>> GetPilotTransactionDetail(string code, int type)
        {
            if (type == 0)
            {
                var trans = from tran in _walletTransrepo.GetAll()
                            join drv in _driverRepo.GetAll() on tran.WalletId equals drv.WalletId
                            where drv.Code == code && tran.IsCaptured == true && tran.IsVerified == false & tran.IsApproved == false
                            orderby tran.CreationTime descending
                            select new WalletTransactionDTO
                            {
                                Id = tran.Id,
                                TransactionType = tran.TransactionType,
                                TransactionAmount = tran.TransactionAmount,
                                TransDescription = tran.TransDescription,
                                TransactionDate = tran.TransactionDate,
                                DriverName = drv.Name,
                                PayTypeDiscription = tran.PayTypeDiscription,
                                PayTypeDes = tran.PayTypeDiscription.ToString(),
                                TransType = tran.TransactionType.ToString(),
                                TransactedBy = tran.TransactedBy,
                                IsSum = tran.IsSum,
                                IsCaptured = tran.IsCaptured,
                            };
                return trans.ToList();
            }
            else if (type == 1)
            {
                var trans = from tran in _walletTransrepo.GetAll()
                            join drv in _driverRepo.GetAll() on tran.WalletId equals drv.WalletId
                            where drv.Code == code && tran.IsCaptured == true && tran.IsVerified == true & tran.IsApproved == false
                            orderby tran.CreationTime descending


                            select new WalletTransactionDTO
                            {
                                Id = tran.Id,
                                TransactionType = tran.TransactionType,
                                TransactionAmount = tran.TransactionAmount,
                                TransDescription = tran.TransDescription,
                                TransactionDate = tran.TransactionDate,
                                DriverName = drv.Name,
                                PayTypeDiscription = tran.PayTypeDiscription,
                                PayTypeDes = tran.PayTypeDiscription.ToString(),
                                TransType = tran.TransactionType.ToString(),
                                TransactedBy = tran.TransactedBy,
                                IsSum = tran.IsSum,
                                IsCaptured = tran.IsCaptured,
                            };
                return trans.ToList();
            }
            else if (type == 2)
            {
                var trans = from tran in _walletTransrepo.GetAll()
                            join drv in _driverRepo.GetAll() on tran.WalletId equals drv.WalletId
                            where drv.Code == code && tran.IsCaptured == true && tran.IsVerified == true & tran.IsApproved == true
                            orderby tran.CreationTime descending

                            select new WalletTransactionDTO
                            {
                                Id = tran.Id,
                                TransactionType = tran.TransactionType,
                                TransactionAmount = tran.TransactionAmount,
                                TransDescription = tran.TransDescription,
                                TransactionDate = tran.TransactionDate,
                                DriverName = drv.Name,
                                PayTypeDiscription = tran.PayTypeDiscription,
                                PayTypeDes = tran.PayTypeDiscription.ToString(),
                                TransType = tran.TransactionType.ToString(),
                                TransactedBy = tran.TransactedBy,
                                IsSum = tran.IsSum,
                                IsCaptured = tran.IsCaptured,
                            };
                return trans.ToList();
            }
            else
            {
                var trans = from tran in _walletTransrepo.GetAll()
                            join drv in _driverRepo.GetAll() on tran.WalletId equals drv.WalletId
                            where drv.Code == code && tran.IsCaptured == false && tran.IsVerified == false & tran.IsApproved == false
                            && (tran.TransactionType == TransactionType.Credit || tran.TransactionType == TransactionType.Debit)
                            orderby tran.CreationTime descending


                            select new WalletTransactionDTO
                            {
                                Id = tran.Id,
                                TransactionType = tran.TransactionType,
                                TransactionAmount = tran.TransactionAmount,
                                TransDescription = tran.TransDescription,
                                TransactionDate = tran.TransactionDate,
                                DriverName = drv.Name,
                                PayTypeDiscription = tran.PayTypeDiscription,
                                PayTypeDes = tran.PayTypeDiscription.ToString(),
                                TransType = tran.TransactionType.ToString(),
                                TransactedBy = tran.TransactedBy,
                                IsSum = tran.IsSum,
                                IsCaptured = tran.IsCaptured,
                            };
                return trans.ToList();
            }
        }
        public async Task<bool> RevertToCapturedTransaction(string code)
        {
            try
            {
                var driver = await GetDriverByCodeAsync(code);
                var pilotWalletTransactions = await (from wt in _walletTransrepo.GetAll() where wt.WalletId == driver.WalletId && wt.IsCaptured == true && wt.IsVerified == true && wt.IsApproved == false select wt).ToListAsync();

                foreach (var item in pilotWalletTransactions)
                {
                    item.IsVerified = false;
                    item.IsVerifiedBy = null;// _serviceHelper.GetCurrentUserEmail();
                    item.IsVerifiedDate = null;// DateTime.Now;
                    item.LastModifierUserId = _serviceHelper.GetCurrentUserId();
                    item.LastModificationTime = DateTime.Now;
                }
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> RevertToUncapturedTransaction(string code)
        {
            try
            {
                var driver = await GetDriverByCodeAsync(code);
                var pilotWalletTransactions = await (from wt in _walletTransrepo.GetAll() where wt.WalletId == driver.WalletId && wt.IsCaptured == true && wt.IsVerified == false && wt.IsApproved == false select wt).ToListAsync();

                foreach (var item in pilotWalletTransactions)
                {
                    item.IsCaptured = false;
                    item.LastModifierUserId = _serviceHelper.GetCurrentUserId();
                    item.LastModificationTime = DateTime.Now;

                }
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> VerifyPilotTransaction(string driverCode)
        {
            try
            {

                var driver = await GetDriverByCodeAsync(driverCode);
                var pilotWalletTransactions = await (from wt in _walletTransrepo.GetAll() where wt.IsCaptured == true && wt.WalletId == driver.WalletId && wt.IsVerified == false && wt.IsApproved == false select wt).ToListAsync();

                foreach (var item in pilotWalletTransactions)
                {
                    item.IsVerified = true;
                    item.IsVerifiedBy = _serviceHelper.GetCurrentUserEmail();
                    item.IsVerifiedDate = DateTime.Now;
                }
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> VerifyAllPilotTransaction()
        {
            try
            {
                var drivers = _driverRepo.GetAll();
                foreach (var driver in drivers)
                {
                    //await VerifyPilotTransaction(driver.Code);
                    var pilotWalletTransactions = await (from wt in _walletTransrepo.GetAll() where wt.IsCaptured == true && wt.WalletId == driver.WalletId && wt.IsVerified == false && wt.IsApproved == false select wt).ToListAsync();

                    foreach (var item in pilotWalletTransactions)
                    {
                        item.IsVerified = true;
                        item.IsVerifiedBy = _serviceHelper.GetCurrentUserEmail();
                        item.IsVerifiedDate = DateTime.Now;
                    }
                }
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> ApprovePilotTransaction(string code)
        {
            try
            {
                var drv = await GetDriverByCodeAsync(code);
                var pilot = _walletTransrepo.GetAll()
                    .Where(x => x.IsCaptured == true && x.WalletId == drv.WalletId && x.IsVerified == true && x.IsApproved == false).ToList();
                if (pilot.Count < 1) { return true; }
                var sum = _walletTransrepo.GetAll()
                    .Where(x => x.IsSum == false && x.WalletId == drv.WalletId && x.PayTypeDiscription != PayTypeDescription.WalletUpdate && x.PayTypeDiscription != PayTypeDescription.WalletDeduction).Sum(s => s.TransactionAmount);
                var wallet = await _walletSvc.GetAsync(drv.WalletId);
                var getTransactedBy = await _empService.GetEmployeesByemailAsync(_serviceHelper.GetCurrentUserEmail());

                wallet.Balance = wallet.Balance - sum;
                foreach (var item in pilot)
                {
                    item.IsApproved = true;
                    item.IsApprovedBy = _serviceHelper.GetCurrentUserEmail();
                    item.IsApprovedDate = DateTime.Now;
                    item.IsSum = true;//Take IsSum here to mean "wallet transactions that has just been applied to the wallet balance"
                    await _unitOfWork.SaveChangesAsync();
                }

                var pilottrandate = _CompanyInforepo.GetAll().FirstOrDefault().PilotPayrollDate;
                _walletTransrepo.Insert(new WalletTransaction
                {
                    TransactionType = TransactionType.WalletDeduction,
                    CreatorUserId = _serviceHelper.GetCurrentUserId(),
                    TransactionAmount = sum,
                    TransDescription = "Salary Approved by: " + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + " ",
                    TransactionDate = pilottrandate,
                    CreationTime = DateTime.Now,
                    WalletId = drv.WalletId,
                    PayTypeDiscription = Core.Domain.Entities.Enums.PayTypeDescription.WalletDeduction,
                    TransactedBy = "" + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + "",
                    IsSum = true //Take IsSum to mean "total wallet transactions amount that has just been applied to the wallet balance"
                });
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public async Task<bool> ApproveAllPilotTransaction()
        {
            try
            {
                var drivers = _driverRepo.GetAll();
                var pilottrandate = _CompanyInforepo.GetAll().FirstOrDefault().PilotPayrollDate;
                foreach (var drv in drivers)
                {
                    //await ApprovePilotTransaction(driver.Code);
                    var pilot = _walletTransrepo.GetAll()
                    .Where(x => x.IsCaptured == true && x.WalletId == drv.WalletId && x.IsVerified == true && x.IsApproved == false).ToList();
                    if (pilot.Count < 1) { continue; }
                    //var sum = _walletTransrepo.GetAll()
                    //    .Where(x => x.IsSum == false && x.WalletId == drv.WalletId && x.PayTypeDiscription != PayTypeDescription.WalletUpdate && x.PayTypeDiscription != PayTypeDescription.WalletDeduction && (x.PayTypeDiscription != PayTypeDescription.Arrears && x.PayTypeDiscription != PayTypeDescription.Bonus)).Sum(s => s.TransactionAmount);
                    var wallet = await _walletSvc.GetAsync(drv.WalletId);
                    var getTransactedBy = await _empService.GetEmployeesByemailAsync(_serviceHelper.GetCurrentUserEmail());
                    var sum = await GetWalletBalances(drv.Code);

                    wallet.Balance = sum["FinalwalbalafterAproval"];
                    foreach (var item in pilot)
                    {
                        item.IsApproved = true;
                        item.IsApprovedBy = _serviceHelper.GetCurrentUserEmail();
                        item.IsApprovedDate = DateTime.Now;
                        item.IsSum = true;//Take IsSum here to mean "wallet transactions that has just been applied to the wallet balance"
                        //await _unitOfWork.SaveChangesAsync();
                    }
                    _walletTransrepo.Insert(new WalletTransaction
                    {
                        TransactionType = TransactionType.WalletDeduction,
                        CreatorUserId = _serviceHelper.GetCurrentUserId(),
                        TransactionAmount = sum["DedutedAmtAfterAproval"],
                        TransDescription = "Salary Approved by: " + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + " ",
                        TransactionDate = pilottrandate,
                        CreationTime = DateTime.Now,
                        WalletId = drv.WalletId,
                        PayTypeDiscription = Core.Domain.Entities.Enums.PayTypeDescription.WalletDeduction,
                        TransactedBy = "" + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + "",
                        IsSum = true //Take IsSum to mean "total wallet transactions amount that has just been applied to the wallet balance"
                    });
                }
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Task<List<WalletTransactionDTO>> PilotPaySlip(SearchDTO search)
        {
            //first day of month of search and year
            var start = new DateTime(search.StartDate.Year, search.StartDate.Month, 1);
            //last day of month and year
            var end = start.AddMonths(1).AddDays(-1);
            var list = from tran in _walletTransrepo.GetAll()
                       join drv in _driverRepo.GetAll() on tran.WalletId equals drv.WalletId
                       where drv.Code == search.Code && (tran.TransactionDate >= start && tran.TransactionDate <= end)
                       && (tran.TransactionType == TransactionType.Credit || tran.TransactionType == TransactionType.Debit) && tran.IsApproved == true && tran.IsVerified == true && tran.IsDeleted == false
                       select new WalletTransactionDTO
                       {
                           DriverName = drv.Name,
                           TransactionType = tran.TransactionType,
                           TransactionAmount = tran.TransactionAmount,
                           TransactionDate = tran.TransactionDate,
                           Code = drv.Code,
                           PayTypeDiscription = tran.PayTypeDiscription,
                           PayTypeDes = tran.PayTypeDiscription.ToString(),
                           TransType = tran.TransactionType.ToString(),
                           TransDescription = tran.TransDescription.ToString()
                       };

            return list.AsNoTracking().ToListAsync();
        }
        public async Task<IPagedList<WalletTransactionDTO>> PilotPaySchedule(DateModel date, int pageNumber, int pageSize, string search)
        {
            //first day of month of search and year
            var start = new DateTime(date.StartDate.Year, date.StartDate.Month, 1);
            //last day of month and year
            var end = start.AddMonths(1).AddDays(-1);

            var schedule = (from p in _walletTransrepo.GetAll()
                            join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                            where (p.TransactionDate >= start && p.TransactionDate <= end) && p.TransactionType == TransactionType.Credit
                            && p.IsApproved == true && p.IsVerified == true
                            select new WalletTransactionDTO
                            {
                                Id = p.Id,
                                Code = d.Code,
                                DriverName = d.Name,
                                DriverBankAccount = d.BankAccount,
                                DriverBankName = d.BankName,
                                TransactionAmount = p.TransactionAmount
                            });
            var sums = schedule.ToList().GroupBy(x => x.Code).Select(dd =>
            new WalletTransactionDTO
            {
                Id = dd.FirstOrDefault().Id,
                Code = dd.FirstOrDefault().Code,
                DriverName = dd.FirstOrDefault().DriverName,
                DriverBankAccount = dd.FirstOrDefault().DriverBankAccount,
                DriverBankName = dd.FirstOrDefault().DriverBankName,
                TransactionAmount = dd.Sum(su => su.TransactionAmount)
            }).ToList();

            return sums.ToPagedList(pageNumber, pageSize);
        }
        public async Task<decimal> GetDeductedWalletBalance(string code)
        {
            var pilotPayRollDate = _CompanyInforepo.GetAll().FirstOrDefault().PilotPayrollDate;
            var getDriverByCode = await GetDriverByCodeAsync(code);

            var walBalance = getDriverByCode.WalletBalance;


            var sumDebit = (from p in _walletTransrepo.GetAll()
                            join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                            where d.Code == code && p.TransactionType == TransactionType.Debit && p.IsApproved == false
                            //&& p.IsSum == false && p.IsCaptured == false && p.IsApproved == false && p.IsVerified == false 
                            && p.IsDeleted == false
                            select p.TransactionAmount).Sum();

            var MonthlyTripAmount = (from p in _walletTransrepo.GetAll()
                                     join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                                     where d.Code == code && p.TransactionType == TransactionType.WalletUpdate
                                     && p.IsDeleted == false && p.TransactionDate == pilotPayRollDate
                                     select p.TransactionAmount).Sum();

            var sumCredit = (from p in _walletTransrepo.GetAll()
                             join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                             where d.Code == code && p.TransactionType == TransactionType.Credit && p.IsApproved == false
                             //&& p.IsSum == false && p.IsCaptured == false  && p.IsVerified == false 
                             && p.IsDeleted == false
                             select p.TransactionAmount).Sum();

            var sumAddPay = (from p in _walletTransrepo.GetAll()
                             join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                             where d.Code == code && (p.PayTypeDiscription == PayTypeDescription.Arrears || p.PayTypeDiscription == PayTypeDescription.Bonus) && p.IsApproved == false
                             //&& p.IsSum == false && p.IsCaptured == false  && p.IsVerified == false 
                             && p.IsDeleted == false
                             select p.TransactionAmount).Sum();

            var subtract = (MonthlyTripAmount - sumDebit) + sumAddPay;
            return subtract;
            //TODO: I was expecting that we'd be minusing debit from credit (credit + walletUpdate) and not from the wallet!!
            //TODO: remove && p.IsCaptured == false && p.IsApproved == false | leave the "IsVerified" to indicate unapplied debit!!
        }


        public async Task<Dictionary<string, decimal>> GetWalletBalances(string code)
        {
            var pilotPayRollDate = _CompanyInforepo.GetAll().FirstOrDefault().PilotPayrollDate;
            var getDriverByCode = await GetDriverByCodeAsync(code);

            var walBalance = getDriverByCode.WalletBalance;

            var oldBalance = getDriverByCode.OldBalance;

            var sumDebit = (from p in _walletTransrepo.GetAll()
                            join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                            where d.Code == code && p.TransactionType == TransactionType.Debit && p.IsApproved == false
                            //&& p.IsSum == false && p.IsCaptured == false && p.IsApproved == false && p.IsVerified == false 
                            && p.IsDeleted == false
                            select p.TransactionAmount).Sum();

            var MonthlyTripAmount = (from p in _walletTransrepo.GetAll()
                                     join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                                     where d.Code == code && p.TransactionType == TransactionType.WalletUpdate
                                     && p.IsDeleted == false && p.TransactionDate == pilotPayRollDate
                                     select p.TransactionAmount).Sum();

            var sumCredit = (from p in _walletTransrepo.GetAll()
                             join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                             where d.Code == code && p.TransactionType == TransactionType.Credit && p.IsApproved == false
                             //&& p.IsSum == false && p.IsCaptured == false && p.IsApproved == false && p.IsVerified == false 
                             && p.IsDeleted == false
                             select p.TransactionAmount).Sum();

            var sumAddPay = (from p in _walletTransrepo.GetAll()
                             join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                             where d.Code == code && (p.PayTypeDiscription == PayTypeDescription.Arrears || p.PayTypeDiscription == PayTypeDescription.Bonus) && p.IsApproved == false
                             && p.IsDeleted == false
                             select p.TransactionAmount).Sum();

            var sumNoBonusNArearsCredit = (from p in _walletTransrepo.GetAll()
                                           join d in _driverRepo.GetAll() on p.WalletId equals d.WalletId
                                           where d.Code == code && p.PayTypeDiscription != PayTypeDescription.Arrears && p.PayTypeDiscription != PayTypeDescription.Bonus
                                           && p.TransactionType == TransactionType.Credit && p.IsApproved == false

                                           select p.TransactionAmount).Sum();

            var subtract = (MonthlyTripAmount - sumDebit) + sumAddPay;

            var FinalwalbalafterAproval = Convert.ToDecimal(0);
            var DedutedAmtAfterAproval = Convert.ToDecimal(0);

            if (walBalance < 0)
            {
                FinalwalbalafterAproval = (walBalance + (sumDebit + sumNoBonusNArearsCredit));
                DedutedAmtAfterAproval = sumDebit + sumNoBonusNArearsCredit;
            }
            else
            {
                FinalwalbalafterAproval = (walBalance - sumDebit) - sumNoBonusNArearsCredit;
                DedutedAmtAfterAproval = sumDebit + sumNoBonusNArearsCredit;
            }



            var result = new Dictionary<string, decimal> {
                { "oldBalance", oldBalance }, {"sumDebit", sumDebit }, {"MonthlyTripAmount",MonthlyTripAmount }, {"sumCredit", sumCredit }, {"subtract",subtract }, {"FinalwalbalafterAproval",FinalwalbalafterAproval }, {"DedutedAmtAfterAproval",DedutedAmtAfterAproval }
            };

            return result;
            //TODO: I was expecting that we'd be minusing debit from credit (credit + walletUpdate) and not from the wallet!!
            //TODO: remove && p.IsCaptured == false && p.IsApproved == false | leave the "IsVerified" to indicate unapplied debit!!
        }


        public async Task<decimal> ResetWalletBalance(string code, decimal Amount)
        {
            var getDriverByCode = await GetDriverByCodeAsync(code);
            if (getDriverByCode == null)
            { throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST); }

            var resetWallet = _walletRepo.GetAll().Where(x => x.Id == getDriverByCode.WalletId).FirstOrDefault();
            resetWallet.Balance = Amount;
            await _unitOfWork.SaveChangesAsync();
            return resetWallet.Balance;
        }
        public async Task<IPagedList<WalletTransactionDTO>> PilotApprovalReport(SearchDTO date, int pageNumber, int pageSize, string search)
        {
            var approvepilot = await _unitOfWork
                    .GetDbContext<ApplicationDbContext>()
                    .Database.ExecuteSqlToObject<WalletTransactionDTO>(@"Exec Sp_PilotApprovalReport", date.StartDate, date.EndDate, date.Code);

            var searchreport = from p in approvepilot
                               where p.Code.Contains(search) || p.DriverName.Contains(search) || p.TransactionAmount.ToString().Contains(search)
                               select new WalletTransactionDTO
                               {
                                   Id = p.Id,
                                   Code = p.Code,
                                   DriverName = p.DriverName,
                                   TransactionAmount = p.TransactionAmount,
                                   WalletId = p.WalletId
                               };

            return searchreport.ToPagedList(pageNumber, pageSize);
        }
        public async Task<List<WalletTransactionDTO>> GetPilotApprovalDetails(DateTime startdate, DateTime enddate, string code)
        {
            var trans = from tran in _walletTransrepo.GetAll()
                        join drv in _driverRepo.GetAll() on tran.WalletId equals drv.WalletId
                        where drv.Code == code && tran.IsCaptured == true && tran.IsVerified == true & tran.IsApproved == true
                        && tran.TransactionDate >= startdate
                        && tran.TransactionDate <= enddate.AddHours(23).AddMinutes(59).AddSeconds(59)
                        orderby tran.CreationTime descending

                        select new WalletTransactionDTO
                        {
                            Id = tran.Id,
                            TransactionType = tran.TransactionType,
                            TransactionAmount = tran.TransactionAmount,
                            TransDescription = tran.TransDescription,
                            TransactionDate = tran.TransactionDate,
                            DriverName = drv.Name,
                            PayTypeDiscription = tran.PayTypeDiscription,
                            PayTypeDes = tran.PayTypeDiscription.ToString(),
                            TransType = tran.TransactionType.ToString(),
                            TransactedBy = tran.TransactedBy,
                            IsSum = tran.IsSum,
                            IsCaptured = tran.IsCaptured,
                        };
            return trans.ToList();
        }

        public Task<IPagedList<WalletTransactionDTO>> GetPilotsCapturedPayment(DateModel date, int pageNumber, int pageSize, string search)
        {
            if (date.Id.ToString() != "0")
            {
                var getcaptured =
                from wt in _walletTransrepo.GetAll()
                join drv in _driverRepo.GetAll() on wt.WalletId equals drv.WalletId
                join wal in _walletRepo.GetAll() on drv.WalletId equals wal.Id
                //where wt.TransactionDate.Month == date.StartDate.Month && wt.TransactionDate.Year == date.EndDate.Year && wt.IsCaptured == true ||
                where (wt.TransactionDate >= date.StartDate && wt.TransactionDate <= date.EndDate) && drv.Id == date.Id &&
                string.IsNullOrWhiteSpace(search)
                orderby wt.TransactionDate descending
                select new WalletTransactionDTO
                {
                    DriverName = drv.Name,
                    Code = drv.Code,
                    Balance = wal.Balance,
                    PayTypeDiscription = wt.PayTypeDiscription,
                    PayTypeDes = wt.PayTypeDiscription.ToString(),
                    TransDescription = wt.TransDescription,
                    TransactionDate = wt.TransactionDate,
                    TransactionAmount = wt.TransactionAmount,
                    IsApproved = wt.IsApproved
                };
                return getcaptured.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            else
            {
                var getcaptured2 =
                from wt in _walletTransrepo.GetAll()
                join drv in _driverRepo.GetAll() on wt.WalletId equals drv.WalletId
                join wal in _walletRepo.GetAll() on drv.WalletId equals wal.Id
                where (wt.TransactionDate >= date.StartDate && wt.TransactionDate <= date.EndDate) &&
                string.IsNullOrWhiteSpace(search) || drv.Name.Contains(search) || drv.Code.Contains(search)
                orderby wt.TransactionDate descending
                select new WalletTransactionDTO
                {
                    DriverName = drv.Name,
                    Code = drv.Code,
                    Balance = wal.Balance,
                    PayTypeDiscription = wt.PayTypeDiscription,
                    PayTypeDes = wt.PayTypeDiscription.ToString(),
                    TransDescription = wt.TransDescription,
                    TransactionDate = wt.TransactionDate,
                    TransactionAmount = wt.TransactionAmount,
                    IsApproved = wt.IsApproved
                };
                return getcaptured2.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
            }
        }


        public async Task<bool> DeactivateOrActiveAccount(int Id)
        {
            var getuser = _driverRepo.Get(Id);

            //var result = getuser.UserId;

            //var user = await _userManager.FindByIdAsync(result.ToString());
            if (getuser.Active)
            {
                getuser.Active = false;
            }
            else
            {
                getuser.Active = true;
            };
            //await _userManager.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }




    //public async Task<IPagedList<WalletTransactionDTO>> PilotApproval(string code, int pageNumber, int pageSize, string search)
    //{
    //    var sum = _walletTransrepo.GetAll()
    //       .Where(x => x.IsSum == false && x.WalletId == driver.WalletId && x.PayTypeDiscription != PayTypeDescription.WalletUpdate)
    //       .GroupBy(i => i.TransactionAmount)
    //       .Select(x => x.Sum(i => i.TransactionAmount));

    //    var trans = (from tran in _walletTransrepo.GetAll()
    //                 join drv in _driverRepo.GetAll() on tran.WalletId equals drv.WalletId
    //                 into drvs
    //                 from drv in drvs.DefaultIfEmpty()
    //                 where drv.Code == code && tran.IsCaptured == true && tran.IsVerified == false & tran.IsApproved == false
    //                 orderby tran.CreationTime descending
    //                 select drv.Code).Select(std => new { std.Code });
    //                //select new WalletTransactionDTO
    //                //{
    //                //    Id = tran.Id,
    //                //    TransactionType = tran.TransactionType,
    //                //    TransactionAmount = tran.TransactionAmount,
    //                //    TransDescription = tran.TransDescription,
    //                //    TransactionDate = tran.TransactionDate,
    //                //    DriverName = drv.Name,
    //                //    PayTypeDiscription = tran.PayTypeDiscription,
    //                //    PayTypeDes = tran.PayTypeDiscription.ToString(),
    //                //    TransType = tran.TransactionType.ToString(),
    //                //    TransactedBy = tran.TransactedBy,
    //                //    IsSum = tran.IsSum,
    //                //    Code = drv.Code,
    //                //    IsCaptured = tran.IsCaptured,
    //                //    IsVerified = tran.IsVerified,
    //                //}).GroupBy(x => x.Code).Select(x => new { x.Key, x.Sum(y => (decimal)y.TransactionAmount)});
    //    return trans.ToPagedList(pageNumber, pageSize);
    //}


}
