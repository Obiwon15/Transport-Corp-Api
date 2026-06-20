using System;
using System.Collections.Generic;
using System.Text;
using IPagedList;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Domain.Entities.Enums;
using LME.Core.Domain.Extensions;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using LME.Core.Exceptions;
using LME.Core.Utils;
using LME.Data.efCore.Context;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using LME.Data.Utils.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using LME.Messaging.Email;
using LME.Messaging.Sms;
using LME.Core.Configuration;
using Microsoft.Extensions.Options;

namespace LME.Business.Services
{
    public interface IMaintenanceReqService
    {
        #region Maintenance Request
        Task AddRequest(MaintenanceRequest model);
        Task<MaintenanceRequest> GetRequest(int Id);
        Task<IPagedList<MaintenanceRequest>> GetAllRequest(int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<MaintenanceRequest>> GetAllRequest(DateModel dateModel, int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<MaintenanceRequest>> GetCancelledRequest(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateRequest(MaintenanceRequest model, int Id);

        Task<bool> VerifyRequest(MaintenanceRequest model, int Id);
        Task<bool> ApproveRequest(MaintenanceRequest model, int Id);
        Task<bool> CancelRequest(MaintenanceRequest model, int Id);
        Task<bool> IssueRequest(MaintenanceRequest model, int Id);
        Task<bool> PayRequest(MaintenanceRequest model, int Id);
        Task DeleteRequest(int Id);
        #endregion

    }
    public class MaintenanceReqService : IMaintenanceReqService
    {
        private readonly IRepository<MaintenanceRequest> _requestRepo;
        private readonly IRepository<Driver> _driverRepo;
        private readonly IRepository<Warehouse> _warehouseRepo;
        private readonly IRepository<WarehouseBin> _warehouseBinRepo;
        private readonly IRepository<Vehicle> _vehicleRepo;
        private readonly IRepository<Inventory> _itemRepo;
        private readonly IRepository<InventoryItem> _itemsRepo;
        private readonly IRepository<Department> _departmentRepo;
        private readonly IRepository<Mechanic> _mechanicRepo;
        private readonly IRepository<Issue> _issueRepo;
        private readonly IRepository<Terminal> _terminalRepo;
        private readonly IRepository<CompanyTypes> _companyTypesRepo;

        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userSvc;

        private readonly IMailService _mailSvc;
        private readonly ISMSService _smsSvc;
        private readonly AppConfig _appConfig;


        public MaintenanceReqService(
            IRepository<MaintenanceRequest> requestRepo,
            IRepository<Warehouse> warehouseRepo,
            IRepository<WarehouseBin> warehouseBinRepo,
            IRepository<Driver> driverRepo,
            IRepository<Vehicle> vehicleRepo,
            IRepository<Inventory> itemRepo,
            IRepository<InventoryItem> itemsRepo,
            IRepository<Department> departmentRepo,
            IRepository<Mechanic> mechanicRepo,
            IRepository<Issue> issueRepo,
            IRepository<Terminal> terminalRepo,
            IRepository<CompanyTypes> companyTypesRepo,

            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            IUserService userSvc,

            IMailService mailSvc,
            ISMSService smsSvc,
            IOptions<AppConfig> appConfig
            )
        {
            _requestRepo = requestRepo;
            _warehouseRepo = warehouseRepo;
            _warehouseBinRepo = warehouseBinRepo;
            _vehicleRepo = vehicleRepo;
            _driverRepo = driverRepo;
            _itemRepo = itemRepo;
            _itemsRepo = itemsRepo;
            _departmentRepo = departmentRepo;
            _mechanicRepo = mechanicRepo;
            _issueRepo = issueRepo;
            _terminalRepo = terminalRepo;
            _companyTypesRepo = companyTypesRepo;

            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;

            _mailSvc = mailSvc;
            _smsSvc = smsSvc;
            _appConfig = appConfig.Value;
        }


        public async Task AddRequest(MaintenanceRequest model)
        {
            //model.VendorName = model.VendorName.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            //var item = _itemRepo.Get(model.ItemID);
            //var items = _itemsRepo.Get(item.ItemID);

            _requestRepo.Insert(new MaintenanceRequest
            {
                RequestDate = DateTime.Now,
                ReferenceNumber = model.ReferenceNumber,
                Description = model.Description,
                Quantity = model.Quantity,
                Price = model.Price,
                Unit = model.Unit,
                DepartmentID = model.DepartmentID,
                DriverID = model.DriverID,
                VehicleRegID = model.VehicleRegID,
                MechanicID = model.MechanicID,
                CreditType = model.CreditType,
                isCaptured = true,
                RequestedBy = $"{currentUser.FirstName} {currentUser.LastName}",
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId,
                RequesterEmail = currentUserEmail,
                IssueId = model.IssueId,
                Note = model.Note,
                //CompanyType = model.CompanyType,
                CompanyTypeID = model.CompanyTypeID,
                TerminalId = model.TerminalId,
                ImageUrl = model.ImageUrl
            });

            // Send sms and email conataining account details
            string smsMessage = $"A maintenance request have been made. Awaiting Approval ";

            
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());
            if (currentUserEmail != null)
            {
                var mail = new Mail(_appConfig.AppEmail, "Maintenance Request Verification!", _appConfig.RequestVerify)
                {
                    Body = smsMessage
                };
                _mailSvc.SendMail(mail);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteRequest(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                //await _requestRepo.DeleteAsync(_requestRepo.FirstOrDefault(x => x.Id == Id));

                var model = _requestRepo.FirstOrDefault(x => x.Id == Id);
                model.IsDeleted = true;
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<MaintenanceRequest>> GetAllRequest(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _requestRepo.GetAll()
                        //join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                        //join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                        //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                        //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                        join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                        join driver in _driverRepo.GetAll() on model.DriverID equals driver.Id
                        join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                        join mechanic in _mechanicRepo.GetAll() on model.MechanicID equals mechanic.Id
                        join issue in _issueRepo.GetAll() on model.IssueId equals issue.Id
                        join terminal in _terminalRepo.GetAll() on model.TerminalId equals terminal.Id
                        join companyType in _companyTypesRepo.GetAll() on model.CompanyTypeID equals companyType.Id

                    where model.CompanyId == currentUser.CompanyId
                    where model.IsDeleted != true
                    where model.IsCancelled == false
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.Description.Contains(searchTerm) ||
                    vehicle.RegistrationNumber.Contains(searchTerm) ||
                    department.Name.Contains(searchTerm) ||
                    driver.Name.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new MaintenanceRequest
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        //WarehouseName = warehouse.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        //DriverName = driver.Name,
                        //VehicleRegName = vehicle.VehicleModelTypeCode,
                        //ItemName = items.ItemName,
                        CreditType = model.CreditType,
                        Description = model.Description,
                        DepartmentName = department.Name,
                        VehicleRegName = vehicle.RegistrationNumber,
                        MechanicName = mechanic.Name,
                        DriverName = driver.Name,
                        Quantity = model.Quantity,
                        Price = model.Price,
                        Unit = model.Unit,
                        RequestedBy = model.RequestedBy,
                        isCaptured = model.isCaptured,
                        isVerified = model.isVerified,
                        isApproved = model.isApproved,
                        isIssued = model.isIssued,
                        IsPaid = model.IsPaid,
                        IssueName = issue.Name,
                        Note = model.Note,
                        VerifiedBy = model.VerifiedBy,
                        //CompanyType = model.CompanyType,
                        TerminalName = terminal.Name,
                        CompanyTypeName = companyType.Name,
                        ImageUrl = model.ImageUrl
                        //QuantityInStock = item.QuantityInStock
                    };

                return await Request.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<IPagedList<MaintenanceRequest>> GetAllRequest(DateModel dateModel, int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _requestRepo.GetAll()
                        //join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                        //join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                        //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                        //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                    join driver in _driverRepo.GetAll() on model.DriverID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                    join mechanic in _mechanicRepo.GetAll() on model.MechanicID equals mechanic.Id
                    join issue in _issueRepo.GetAll() on model.IssueId equals issue.Id
                    join terminal in _terminalRepo.GetAll() on model.TerminalId equals terminal.Id
                    join companyType in _companyTypesRepo.GetAll() on model.CompanyTypeID equals companyType.Id

                    where model.CompanyId == currentUser.CompanyId
                    where model.CreationTime >= dateModel.StartDate && model.CreationTime <= dateModel.EndDate &&
                    (dateModel.DriverId == null || dateModel.DriverId == 0 || dateModel.DriverId == driver.Id) && //&& dateModel.MechanicId == mechanic.Id
                    (dateModel.MechanicId == null || dateModel.MechanicId == 0 || dateModel.MechanicId == mechanic.Id) &&
                    (dateModel.VehicleId == null || dateModel.VehicleId == 0 || dateModel.VehicleId == vehicle.Id) &&
                    (dateModel.CreditType == "" || dateModel.CreditType == null || dateModel.CreditType == model.CreditType)// || dateModel.CreditType.ToLower().ToString() == model.CreditType.ToString())
                    where model.IsDeleted != true
                    where model.IsCancelled == false
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.Description.Contains(searchTerm) ||
                    vehicle.RegistrationNumber.Contains(searchTerm) ||
                    department.Name.Contains(searchTerm) ||
                    driver.Name.Contains(searchTerm)
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new MaintenanceRequest
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        CreditType = model.CreditType,
                        Description = model.Description,
                        DepartmentName = department.Name,
                        VehicleRegName = vehicle.RegistrationNumber,
                        MechanicName = mechanic.Name,
                        DriverName = driver.Name,
                        Quantity = model.Quantity,
                        Price = model.Price,
                        Unit = model.Unit,
                        RequestedBy = model.RequestedBy,
                        isCaptured = model.isCaptured,
                        isVerified = model.isVerified,
                        isApproved = model.isApproved,
                        isIssued = model.isIssued,
                        IsPaid = model.IsPaid,
                        IssueName = issue.Name,
                        Note = model.Note,
                        VerifiedBy = model.VerifiedBy,
                        //CompanyType = model.CompanyType,
                        TerminalName = terminal.Name,
                        CompanyTypeName = companyType.Name,
                        ImageUrl = model.ImageUrl
                    };

                return await Request.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<IPagedList<MaintenanceRequest>> GetCancelledRequest(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _requestRepo.GetAll()
                        //join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                        //join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                        //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                        //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                        join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                        join driver in _driverRepo.GetAll() on model.VehicleRegID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                    join terminal in _terminalRepo.GetAll() on model.TerminalId equals terminal.Id
                    join companyType in _companyTypesRepo.GetAll() on model.CompanyTypeID equals companyType.Id

                    where model.CompanyId == currentUser.CompanyId
                    where model.IsDeleted != true
                    where model.IsCancelled == true
                    where string.IsNullOrWhiteSpace(searchTerm)// ||
                    //model.VendorName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new MaintenanceRequest
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        //WarehouseName = warehouse.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        //DriverName = driver.Name,
                        //VehicleRegName = vehicle.VehicleModelTypeCode,
                        //ItemName = items.ItemName,
                        //DepartmentName = department.Name,
                        //Quantity = model.Quantity,
                        //Price = model.Price,
                        //Unit = model.Unit,
                        Description = model.Description,
                        DepartmentName = department.Name,
                        VehicleRegName = vehicle.RegistrationNumber,
                        DriverName = driver.Name,
                        Quantity = model.Quantity,
                        Price = model.Price,
                        Unit = model.Unit,
                        RequestedBy = model.RequestedBy,
                        isCaptured = model.isCaptured,
                        isVerified = model.isVerified,
                        isApproved = model.isApproved,
                        isIssued = model.isIssued,
                        IsPaid = model.IsPaid,
                        Note = model.Note,
                        CancelledBy = model.CancelledBy,
                        //CompanyType = model.CompanyType,
                        TerminalName = terminal.Name,
                        CompanyTypeName = companyType.Name,
                        ImageUrl = model.ImageUrl
                        //QuantityInStock = item.QuantityInStock
                    };

                return await Request.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<MaintenanceRequest> GetRequest(int Id)
        {
            var model = _requestRepo.FirstOrDefault(x => x.Id == Id);

            //var vendorType = _vendorTypesRepo.FirstOrDefault(x => x.Id == model.VendorTypeID);


            return new MaintenanceRequest
            {
                Id = model.Id,
                RequestDate = DateTime.Now,
                ReferenceNumber = model.ReferenceNumber,
                Description = model.Description,
                DepartmentID = model.DepartmentID,
                Quantity = model.Quantity,
                Price = model.Price,
                Unit = model.Unit,
                RequestedBy = model.RequestedBy,
                //WarehouseID = model.WarehouseID,
                //WarehouseBinID = model.WarehouseBinID,
                DriverID = model.DriverID,
                //DepartmentID = model.DepartmentID,
                VehicleRegID = model.VehicleRegID,
                Note = model.Note,
                //CompanyType = model.CompanyType,
                MechanicID = model.MechanicID,
                TerminalId = model.TerminalId,
                CompanyTypeID = model.CompanyTypeID,
                ImageUrl = model.ImageUrl
                //ItemID = model.ItemID,
                //IssueId = model.IssueId,
                //Quantity = model.Quantity,
                //Price = model.Price,
                //Unit = model.Unit,
            };
        }

        public async Task<bool> UpdateRequest(MaintenanceRequest model, int Id)
        {
            var Request = _requestRepo.FirstOrDefault(x => x.Id == Id);

            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);


            Request.RequestDate = DateTime.Now;
            Request.ReferenceNumber = model.ReferenceNumber;
            Request.Description = model.Description;
            Request.DepartmentID = model.DepartmentID;
            Request.VehicleRegID = model.VehicleRegID;
            Request.MechanicName = model.MechanicName;
            Request.DriverID = model.DriverID;
            Request.Quantity = model.Quantity;
            Request.Price = model.Price;
            Request.Unit = model.Unit;
            Request.CreditType = model.CreditType;
            Request.IssueId = model.IssueId;
            Request.Note = model.Note;
            //Request.CompanyType = model.CompanyType;
            Request.MechanicID = model.MechanicID;
            Request.TerminalId = model.TerminalId;
            Request.CompanyTypeID = model.CompanyTypeID;
            Request.ImageUrl = model.ImageUrl;
            //Request.RequestedBy = $"{currentUser.FirstName} {currentUser.LastName}";
            //Request.WarehouseID = model.WarehouseID;
            //Request.WarehouseBinID = model.WarehouseBinID;
            //Request.DriverID = model.DriverID;
            //Request.VehicleRegID = model.VehicleRegID;
            //Request.ItemID = model.ItemID;
            //Request.DepartmentID = model.DepartmentID;
            //Request.Quantity = model.Quantity;
            //Request.Price = model.Price;
            //Request.Unit = model.Unit;
            //Request.IssueId = model.IssueId;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> VerifyRequest(MaintenanceRequest model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _requestRepo.FirstOrDefault(x => x.Id == Id);

            Request.isVerified = true;
            Request.VerifiedDate = DateTime.Now;
            Request.VerifiedBy = $"{currentUser.FirstName} {currentUser.LastName}";

            // Send sms and email conataining account details
            string smsMessage = $"A maintenance request has been verified. Awaiting your approval";
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());

            if (currentUserEmail != null)
            {
                var mail = new Mail(_appConfig.AppEmail, "Verified! Awaiting Approval!", _appConfig.RequestApproval)
                {
                    Body = smsMessage
                };
                _mailSvc.SendMail(mail);
            }

            await _unitOfWork.SaveChangesAsync();

            return true;
        }


        public async Task<bool> ApproveRequest(MaintenanceRequest model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _requestRepo.FirstOrDefault(x => x.Id == Id);

            Request.isApproved = true;
            Request.ApprovedDate = DateTime.Now;
            Request.ApprovedBy = $"{currentUser.FirstName} {currentUser.LastName}";

            // Send sms and email conataining account details
            string smsMessage = $"A service request has been approved. Awaiting payment.";
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());

            if (currentUserEmail != null)
            {
                var mail = new Mail(_appConfig.AppEmail, "Approved! Awaiting payment", _appConfig.RequestPayment)
                {
                    Body = smsMessage
                };
                _mailSvc.SendMail(mail);
            }

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CancelRequest(MaintenanceRequest model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _requestRepo.FirstOrDefault(x => x.Id == Id);

            Request.IsCancelled = true;
            Request.CancelledDate = DateTime.Now;
            Request.CancelledBy = $"{currentUser.FirstName} {currentUser.LastName}";

            // Send sms and email conataining account details
            string smsMessage = $"Your request has been cancelled.";
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());

            if (currentUserEmail != null)
            {
                var mail = new Mail(_appConfig.AppEmail, "Cancelled Request!", Request.RequesterEmail)
                {
                    Body = smsMessage
                };
                _mailSvc.SendMail(mail);
            }

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IssueRequest(MaintenanceRequest model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _requestRepo.FirstOrDefault(x => x.Id == Id);
            //var item = _itemRepo.FirstOrDefault(x => x.Id == Request.ItemID);

            Request.isIssued = true;
            Request.IssuedDate = DateTime.Now;
            Request.IssuedBy = $"{currentUser.FirstName} {currentUser.LastName}";
            //Request.QuantityInStock = item.QuantityInStock - Request.Quantity;
            //item.QuantityInStock = Request.QuantityInStock;
            //item.QuantityReleased += Request.Quantity;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PayRequest(MaintenanceRequest model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _requestRepo.FirstOrDefault(x => x.Id == Id);
            //var item = _itemRepo.FirstOrDefault(x => x.Id == Request.ItemID);

            Request.IsPaid = true;
            Request.PaidDate = DateTime.Now;
            Request.PaymentApprovalBy = $"{currentUser.FirstName} {currentUser.LastName}";
            //Request.QuantityInStock = item.QuantityInStock - Request.Quantity;
            //item.QuantityInStock = Request.QuantityInStock;
            //item.QuantityReleased += Request.Quantity;

            // Send sms and email conataining account details
            string smsMessage = $"Payment for your request has been made.";
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());

            if (currentUserEmail != null)
            {
                var mail = new Mail(_appConfig.AppEmail, "Payment made!", Request.RequesterEmail)
                {
                    Body = smsMessage
                };
                _mailSvc.SendMail(mail);
            }

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

    }
}
