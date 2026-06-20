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
    public interface IInventoryRequestsService
    {
        #region Inventory Request
        Task AddRequest(InventoryRequests model);
        Task<InventoryRequests> GetRequest(int Id);
        Task<IPagedList<InventoryRequests>> GetAllRequests(int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<InventoryRequests>> GetAllRequests(DateModel dateModel, int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<InventoryRequests>> GetAllDebits(int pageNumber, int pageSize, string searchTerm);

        Task<IPagedList<InventoryRequests>> GetRequests(DateModel dateModel, int pageNumber, int pageSize, string searchTerm);

        Task<IPagedList<InventoryRequests>> GetCancelledRequests(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateRequest(InventoryRequests model, int Id);

        Task<bool> VerifyRequest(InventoryRequests model, int Id);
        Task<bool> VerifyRequest(List<InventoryRequests> model);
        Task<bool> VerifyRequest(List<int> model);
        Task<bool> IssueRequest(List<int> model);
        Task<bool> ApproveRequest(List<int> model);
        Task<bool> ApproveRequest(InventoryRequests model, int Id);
        Task<bool> CancelRequest(InventoryRequests model, int Id);
        Task<bool> IssueRequest(InventoryRequests model, int Id);
        Task<bool> DebitCaptured(InventoryRequests model, int Id);
        Task DeleteRequest(int Id);
        #endregion

    }
    public class InventoryRequestsService : IInventoryRequestsService
    {
        private readonly IRepository<InventoryRequests> _RequestRepo;
        private readonly IRepository<Driver> _driverRepo;
        private readonly IRepository<Warehouse> _warehouseRepo;
        private readonly IRepository<WarehouseBin> _warehouseBinRepo;
        private readonly IRepository<Vehicle> _vehicleRepo;
        private readonly IRepository<Inventory> _itemRepo;
        private readonly IRepository<InventoryItem> _itemsRepo;
        private readonly IRepository<Department> _departmentRepo;
        private readonly IRepository<Mechanic> _mechanicRepo;
        private readonly IRepository<Terminal> _terminalRepo;
        private readonly IRepository<CompanyTypes> _companyTypesRepo;

        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userSvc;

        private readonly IMailService _mailSvc;
        private readonly ISMSService _smsSvc;
        private readonly AppConfig _appConfig;


        public InventoryRequestsService(

            IRepository<InventoryRequests> RequestRepo,
            IRepository<Warehouse> warehouseRepo,
            IRepository<WarehouseBin> warehouseBinRepo,
            IRepository<Driver> driverRepo,
            IRepository<Vehicle> vehicleRepo,
            IRepository<Inventory> itemRepo,
            IRepository<InventoryItem> itemsRepo,
            IRepository<Department> departmentRepo,
            IRepository<Mechanic> mechanicRepo,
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
            _RequestRepo = RequestRepo;
            _warehouseRepo = warehouseRepo;
            _warehouseBinRepo = warehouseBinRepo;
            _vehicleRepo = vehicleRepo;
            _driverRepo = driverRepo;
            _itemRepo = itemRepo;
            _itemsRepo = itemsRepo;
            _departmentRepo = departmentRepo;
            _mechanicRepo = mechanicRepo;
            _terminalRepo = terminalRepo;
            _companyTypesRepo = companyTypesRepo;

            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;

            _mailSvc = mailSvc;
            _smsSvc = smsSvc;
            _appConfig = appConfig.Value;

        }

        public async Task AddRequest(InventoryRequests model)
        {
            //model.VendorName = model.VendorName.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var item = _itemRepo.Get(model.ItemID);
            var items = _itemsRepo.Get(item.ItemID);

            var referenceNumber = _RequestRepo.GetAll().Where(x => x.ReferenceNumber == model.ReferenceNumber);

                if (referenceNumber.Count() > 0)
            {
                throw await _serviceHelper.GetExceptionAsync("REFERENCE CODE ALREADY EXIST");
                return;
            }

            _RequestRepo.Insert(new InventoryRequests
            {
                RequestDate = DateTime.Now,
                ReferenceNumber = model.ReferenceNumber,
                WarehouseID = model.WarehouseID,
                WarehouseBinID = model.WarehouseBinID,
                DriverID = model.DriverID,
                VehicleRegID = model.VehicleRegID,
                ItemID = model.ItemID,
                Quantity = model.Quantity,
                Price = model.Price,
                Unit = model.Unit,
                DepartmentID = model.DepartmentID,
                IssueId = model.IssueId,
                CreditType = model.CreditType,
                isCaptured = true,
                RequestedBy = $"{currentUser.FirstName} {currentUser.LastName}",
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId,
                RequesterEmail = currentUserEmail,
                MechanicID = model.MechanicID,
                ItemTwoID = model.ItemTwoID,
                ItemThreeID = model.ItemThreeID,
                ItemFourID = model.ItemFourID,
                Note = model.Note,
                //CompanyType = model.CompanyType,
                TerminalId = model.TerminalId,
                CompanyTypeID = model.CompanyTypeID
            });

            await _unitOfWork.SaveChangesAsync();

            // Send sms and email conataining account details
            string smsMessage = $"Request have been made for {model.Quantity} unit/s of {items.ItemName}. Awaiting your verification";
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());

            if (currentUserEmail != null)
            {
                var mail = new Mail(_appConfig.AppEmail, "Awaiting Verification!", _appConfig.RequestVerify)
                {
                    Body = smsMessage
            };
                _mailSvc.SendMail(mail);
            }

            //await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteRequest(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                //await _RequestRepo.DeleteAsync(_RequestRepo.FirstOrDefault(x => x.Id == Id));

                var model = _RequestRepo.FirstOrDefault(x => x.Id == Id);
                model.IsDeleted = true;
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<InventoryRequests>> GetAllRequests(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _RequestRepo.GetAll()
                    // Item => Inventory
                    join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    //join itemTwo in _itemRepo.GetAll() on model.ItemTwoID equals itemTwo.Id
                    //join itemThree in _itemRepo.GetAll() on model.ItemThreeID equals itemThree.Id
                    //join itemFour in _itemRepo.GetAll() on model.ItemFourID equals itemFour.Id
                    // Items => InventoryItem
                    join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                    //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                    join driver in _driverRepo.GetAll() on model.DriverID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                    join mechanic in _mechanicRepo.GetAll() on model.MechanicID equals mechanic.Id
                    join terminal in _terminalRepo.GetAll() on model.TerminalId equals terminal.Id
                    join companyType in _companyTypesRepo.GetAll() on model.CompanyTypeID equals companyType.Id

                    where model.CompanyId == currentUser.CompanyId
                    where model.IsDeleted != true
                    where model.IsCancelled == false
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    items.ItemName.Contains(searchTerm) ||
                    model.ReferenceNumber.Contains(searchTerm) ||
                    model.CreditType.Contains(searchTerm) ||
                    driver.Name.Contains(searchTerm) ||
                    vehicle.RegistrationNumber.Contains(searchTerm) ||
                    department.Name.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new InventoryRequests
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        CreditType = model.CreditType,
                        //WarehouseName = warehouse.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        DriverName = driver.Name,
                        VehicleRegName = vehicle.RegistrationNumber,
                        ItemName = items.ItemName,
                        DepartmentName = department.Name,
                        Quantity = model.Quantity,
                        Price = model.Price,
                        Unit = item.Unit,
                        RequestedBy = model.RequestedBy,
                        isCaptured = model.isCaptured,
                        isVerified = model.isVerified,
                        isApproved = model.isApproved,
                        isIssued = model.isIssued,
                        QuantityInStock = item.QuantityInStock,
                        MechanicName = mechanic.Name,
                        Note = model.Note,
                        VerifiedBy = model.VerifiedBy,
                        //CompanyType = model.CompanyType,
                        TerminalName = terminal.Name,
                        CompanyTypeName = companyType.Name,
                        DebitCaptured = model.DebitCaptured
                        //ItemTwoName = itemTwo.ItemName,
                        //ItemThreeName = itemThree.ItemName,
                        //ItemFourName = itemFour.ItemName
                    };

                return await Request.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<IPagedList<InventoryRequests>> GetAllRequests(DateModel dateModel, int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _RequestRepo.GetAll()
                        // Item => Inventory
                    join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    //join itemTwo in _itemRepo.GetAll() on model.ItemTwoID equals itemTwo.Id
                    //join itemThree in _itemRepo.GetAll() on model.ItemThreeID equals itemThree.Id
                    //join itemFour in _itemRepo.GetAll() on model.ItemFourID equals itemFour.Id
                    // Items => InventoryItem
                    join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                    //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                    join driver in _driverRepo.GetAll() on model.DriverID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                    join mechanic in _mechanicRepo.GetAll() on model.MechanicID equals mechanic.Id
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
                    model.ReferenceNumber.Contains(searchTerm) ||
                    model.CreditType.Contains(searchTerm) ||
                    items.ItemName.Contains(searchTerm) ||
                    driver.Name.Contains(searchTerm) ||
                    vehicle.RegistrationNumber.Contains(searchTerm) ||
                    department.Name.Contains(searchTerm)
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new InventoryRequests
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        CreditType = model.CreditType,
                        //WarehouseName = warehouse.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        DriverName = driver.Name,
                        VehicleRegName = vehicle.RegistrationNumber,
                        ItemName = items.ItemName,
                        DepartmentName = department.Name,
                        Quantity = model.Quantity,
                        Price = model.Price,
                        Unit = item.Unit,
                        RequestedBy = model.RequestedBy,
                        isCaptured = model.isCaptured,
                        isVerified = model.isVerified,
                        isApproved = model.isApproved,
                        isIssued = model.isIssued,
                        QuantityInStock = item.QuantityInStock,
                        MechanicName = mechanic.Name,
                        Note = model.Note,
                        VerifiedBy = model.VerifiedBy,
                        //CompanyType = model.CompanyType,
                        TerminalName = model.TerminalName,
                        CompanyTypeName = companyType.Name,
                        DebitCaptured = model.DebitCaptured
                        //ItemTwoName = itemTwo.ItemName,
                        //ItemThreeName = itemThree.ItemName,
                        //ItemFourName = itemFour.ItemName
                    };

                return await Request.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<IPagedList<InventoryRequests>> GetCancelledRequests(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _RequestRepo.GetAll()
                    join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                    //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    //join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                    //join driver in _driverRepo.GetAll() on model.VehicleRegID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                    join terminal in _terminalRepo.GetAll() on model.TerminalId equals terminal.Id
                    join companyType in _companyTypesRepo.GetAll() on model.CompanyTypeID equals companyType.Id

                    where model.CompanyId == currentUser.CompanyId
                    where model.IsDeleted != true
                    where model.IsCancelled == true
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    items.ItemName.Contains(searchTerm) ||
                    //driver.Name.Contains(searchTerm) ||
                    //vehicle.RegistrationNumber.Contains(searchTerm) ||
                    department.Name.Contains(searchTerm)
                    //model.VendorName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new InventoryRequests
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        CreditType = model.CreditType,
                        //WarehouseName = warehouse.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        //DriverName = driver.Name,
                        //VehicleRegName = vehicle.VehicleModelTypeCode,
                        ItemName = items.ItemName,
                        DepartmentName = department.Name,
                        Quantity = model.Quantity,
                        Price = model.Price,
                        Unit = model.Unit,
                        RequestedBy = model.RequestedBy,
                        isCaptured = model.isCaptured,
                        isVerified = model.isVerified,
                        isApproved = model.isApproved,
                        isIssued = model.isIssued,
                        QuantityInStock = item.QuantityInStock,
                        Note = model.Note,
                        CancelledBy = model.CancelledBy,
                        //CompanyType = model.CompanyType,
                        CompanyTypeName = companyType.Name,
                        TerminalName = model.TerminalName,
                        DebitCaptured = model.DebitCaptured
                    };

                return await Request.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<InventoryRequests> GetRequest(int Id)
        {
            var model = _RequestRepo.FirstOrDefault(x => x.Id == Id);

            //var vendorType = _vendorTypesRepo.FirstOrDefault(x => x.Id == model.VendorTypeID);


            return new InventoryRequests
            {
                Id = model.Id,
                RequestDate = model.RequestDate,
                ReferenceNumber = model.ReferenceNumber,
                WarehouseID = model.WarehouseID,
                WarehouseBinID = model.WarehouseBinID,
                DriverID = model.DriverID,
                DepartmentID = model.DepartmentID,
                VehicleRegID = model.VehicleRegID,
                ItemID = model.ItemID,
                IssueId = model.IssueId,
                Quantity = model.Quantity,
                Price = model.Price,
                Unit = model.Unit,
                MechanicID = model.MechanicID,
                ItemTwoID = model.ItemTwoID,
                ItemThreeID = model.ItemThreeID,
                ItemFourID = model.ItemFourID,
                CreditType = model.CreditType,
                Note = model.Note,
                //CompanyType = model.CompanyType,
                TerminalId = model.TerminalId,
                CompanyTypeID = model.CompanyTypeID,
                DebitCaptured = model.DebitCaptured
            };
        }

        public async Task<bool> UpdateRequest(InventoryRequests model, int Id)
        {
            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);

            Request.RequestDate = DateTime.Now;
            Request.ReferenceNumber = model.ReferenceNumber;
            Request.WarehouseID = model.WarehouseID;
            Request.WarehouseBinID = model.WarehouseBinID;
            Request.DriverID = model.DriverID;
            Request.VehicleRegID = model.VehicleRegID;
            Request.ItemID = model.ItemID;
            Request.DepartmentID = model.DepartmentID;
            Request.Quantity = model.Quantity;
            Request.Price = model.Price;
            Request.Unit = model.Unit;
            Request.IssueId = model.IssueId;
            Request.MechanicID = model.MechanicID;
            Request.ItemTwoID = model.ItemTwoID;
            Request.ItemThreeID = model.ItemThreeID;
            Request.ItemFourID = model.ItemFourID;
            Request.CreditType = model.CreditType;
            Request.Note = model.Note;
            //Request.CompanyType = model.CompanyType;
            Request.TerminalId = model.TerminalId;
            Request.CompanyTypeID = model.CompanyTypeID;
            Request.DebitCaptured = model.DebitCaptured;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> VerifyRequest(InventoryRequests model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            

            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);

            var item = _itemRepo.Get(Request.ItemID);
            var items = _itemsRepo.Get(item.ItemID);

            Request.isVerified = true;
            Request.VerifiedDate = DateTime.Now;
            Request.VerifiedBy = $"{currentUser.FirstName} {currentUser.LastName}";

            // Send sms and email conataining account details
            string smsMessage = $"Request for {Request.Quantity} unit/s of {items.ItemName} has been verified. Awaiting your approval";
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());

            if (currentUserEmail != null)
            {
                var mail = new Mail(_appConfig.AppEmail, "Awaiting Approval!", _appConfig.RequestApproval)
                {
                    Body = smsMessage
                };
                _mailSvc.SendMail(mail);
            }

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> VerifyRequest(List<InventoryRequests> model)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            foreach (var item in model)
            {
                item.isVerified = true;
                item.VerifiedDate = DateTime.Now;
                item.VerifiedBy = $"{currentUser.FirstName} {currentUser.LastName}";
            }


            // Send sms and email conataining account details
            //string smsMessage = $"Request for {Request.Quantity} unit/s of {items.ItemName} has been verified. Awaiting your approval";
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());

            //if (currentUserEmail != null)
            //{
            //    var mail = new Mail(_appConfig.AppEmail, "Awaiting Approval!", _appConfig.RequestApproval)
            //    {
            //        Body = smsMessage
            //    };
            //    _mailSvc.SendMail(mail);
            //}

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> VerifyRequest(List<int> model)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            foreach (var item in model)
            {
                var request = _RequestRepo.Get(item);
                request.isVerified = true;
                request.VerifiedDate = DateTime.Now;
                request.VerifiedBy = $"{currentUser.FirstName} {currentUser.LastName}";
            }


            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ApproveRequest(InventoryRequests model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);

            var item = _itemRepo.Get(Request.ItemID);
            var items = _itemsRepo.Get(item.ItemID);

            Request.isApproved = true;
            Request.ApprovedDate = DateTime.Now;
            Request.ApprovedBy = $"{currentUser.FirstName} {currentUser.LastName}";

            // Send sms and email conataining account details
            string smsMessage = $"Request for {Request.Quantity} unit/s of {items.ItemName} has been approved and ready to be issued out.";
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());

            if (currentUserEmail != null)
            {
                var mail = new Mail(_appConfig.AppEmail, "Approved! Good to go", _appConfig.RequestIssue)
                {
                    Body = smsMessage
                };
                _mailSvc.SendMail(mail);
            }

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ApproveRequest(List<int> model)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            foreach (var item in model)
            {
                var Request = _RequestRepo.FirstOrDefault(x => x.Id == item);
                Request.isApproved = true;
                Request.ApprovedDate = DateTime.Now;
                Request.ApprovedBy = $"{currentUser.FirstName} {currentUser.LastName}";
            }

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CancelRequest(InventoryRequests model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);

                        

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

        public async Task<bool> IssueRequest(InventoryRequests model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);
            var item = _itemRepo.FirstOrDefault(x => x.Id == Request.ItemID);

            var itemz = _itemRepo.Get(Request.ItemID);
            var items = _itemsRepo.Get(itemz.ItemID);
           
            var driver = _driverRepo.Get(Request.DriverID);
            
            if (Request.isIssued)
            {
                return true;
            }

            Request.isIssued = true;
            Request.IssuedDate = DateTime.Now;
            Request.QuantityInStock = item.QuantityInStock - Request.Quantity;
            Request.IssuedBy = $"{currentUser.FirstName} {currentUser.LastName}";
            item.QuantityInStock = Request.QuantityInStock;
            item.QuantityReleased += Request.Quantity;

            // Send sms and email conataining account details
            string smsMessage = $"Request for {Request.Quantity} unit/s of {items.ItemName} has been approved and ready to be issued out.";
            _smsSvc.SendSMSNow(smsMessage, recipient: driver.Phone1.ToNigeriaMobile());

            await _unitOfWork.SaveChangesAsync();

            return true;
        }


        public async Task<bool> IssueRequest(List<int> model)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

           
            foreach (var ittem in model)
            {

                var Request = _RequestRepo.FirstOrDefault(x => x.Id == ittem);
                var item = _itemRepo.FirstOrDefault(x => x.Id == Request.ItemID);

                var itemz = _itemRepo.Get(Request.ItemID);
                var items = _itemsRepo.Get(itemz.ItemID);

                var driver = _driverRepo.Get(Request.DriverID);

                Request.isIssued = true;
                Request.IssuedDate = DateTime.Now;
                Request.QuantityInStock = item.QuantityInStock - Request.Quantity;
                Request.IssuedBy = $"{currentUser.FirstName} {currentUser.LastName}";
                item.QuantityInStock = Request.QuantityInStock;
                item.QuantityReleased += Request.Quantity;

                // Send sms and email conataining account details
                string smsMessage = $"Request for {Request.Quantity} unit/s of {items.ItemName} has been approved and ready to be issued out.";
                _smsSvc.SendSMSNow(smsMessage, recipient: driver.Phone1.ToNigeriaMobile());
            }


            await _unitOfWork.SaveChangesAsync();

            return true;
        }


        public async Task<bool> DebitCaptured(InventoryRequests model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);
           

            Request.DebitCaptured = true;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IPagedList<InventoryRequests>> GetRequests(DateModel dateModel, int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _RequestRepo.GetAll()
                        // Item => Inventory
                    join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    //join itemTwo in _itemRepo.GetAll() on model.ItemTwoID equals itemTwo.Id
                    //join itemThree in _itemRepo.GetAll() on model.ItemThreeID equals itemThree.Id
                    //join itemFour in _itemRepo.GetAll() on model.ItemFourID equals itemFour.Id
                    // Items => InventoryItem
                    join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                    //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                    join driver in _driverRepo.GetAll() on model.DriverID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                    join mechanic in _mechanicRepo.GetAll() on model.MechanicID equals mechanic.Id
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
                    items.ItemName.Contains(searchTerm) ||
                    driver.Name.Contains(searchTerm) ||
                    vehicle.RegistrationNumber.Contains(searchTerm) ||
                    department.Name.Contains(searchTerm) ||
                    model.CreditType.Contains(searchTerm)
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new InventoryRequests
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        CreditType = model.CreditType,
                        //WarehouseName = warehouse.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        DriverName = driver.Name,
                        VehicleRegName = vehicle.RegistrationNumber,
                        ItemName = items.ItemName,
                        DepartmentName = department.Name,
                        Quantity = model.Quantity,
                        Price = model.Price,
                        Unit = model.Unit,
                        RequestedBy = model.RequestedBy,
                        isCaptured = model.isCaptured,
                        isVerified = model.isVerified,
                        isApproved = model.isApproved,
                        isIssued = model.isIssued,
                        QuantityInStock = item.QuantityInStock,
                        MechanicName = mechanic.Name,
                        Note = model.Note,
                        VerifiedBy = model.VerifiedBy,
                        //CompanyType = model.CompanyType,
                        TerminalName = model.TerminalName,
                        CompanyTypeName = companyType.Name,
                        DebitCaptured = model.DebitCaptured
                        //ItemTwoName = itemTwo.ItemName,
                        //ItemThreeName = itemThree.ItemName,
                        //ItemFourName = itemFour.ItemName
                    };

                return await Request.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        //public async Task<IPagedList<InventoryRequests>> GetAllDebits(DateModel dateModel, int pageNumber, int pageSize, string searchTerm)
        //{
        //    var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
        //    var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
        //    try
        //    {
        //        var Request =
        //            from model in _RequestRepo.GetAll()
        //                // Item => Inventory
        //            join item in _itemRepo.GetAll() on model.ItemID equals item.Id
        //            join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
        //            join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
        //            join driver in _driverRepo.GetAll() on model.DriverID equals driver.Id
        //            join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
        //            join mechanic in _mechanicRepo.GetAll() on model.MechanicID equals mechanic.Id
        //            join terminal in _terminalRepo.GetAll() on model.TerminalId equals terminal.Id
        //            join companyType in _companyTypesRepo.GetAll() on model.CompanyTypeID equals companyType.Id

        //            where model.CompanyId == currentUser.CompanyId
        //            where model.CreationTime >= dateModel.StartDate && model.CreationTime <= dateModel.EndDate &&
        //            (dateModel.DriverId == null || dateModel.DriverId == 0 || dateModel.DriverId == driver.Id) && //&& dateModel.MechanicId == mechanic.Id
        //            (dateModel.MechanicId == null || dateModel.MechanicId == 0 || dateModel.MechanicId == mechanic.Id) &&
        //            (dateModel.VehicleId == null || dateModel.VehicleId == 0 || dateModel.VehicleId == vehicle.Id) &&
        //            (dateModel.CreditType == "" || dateModel.CreditType == null || dateModel.CreditType == model.CreditType)// || dateModel.CreditType.ToLower().ToString() == model.CreditType.ToString())
                    
        //            where model.CreditType == "Debit"
        //            where model.IsDeleted != true
        //            where model.IsCancelled == false
        //            where string.IsNullOrWhiteSpace(searchTerm) ||
        //            items.ItemName.Contains(searchTerm) ||
        //            driver.Name.Contains(searchTerm) ||
        //            vehicle.RegistrationNumber.Contains(searchTerm) ||
        //            department.Name.Contains(searchTerm)
        //            //Warehouse.WarehouseCode.Contains(searchTerm)
        //            orderby model.CreationTime descending

        //            select new InventoryRequests
        //            {
        //                Id = model.Id,
        //                RequestDate = model.RequestDate,
        //                ReferenceNumber = model.ReferenceNumber,
        //                CreditType = model.CreditType,
        //                //WarehouseName = warehouse.WarehouseName,
        //                //WarehouseBinName = warehouseBin.WarehouseBinName,
        //                DriverName = driver.Name,
        //                VehicleRegName = vehicle.RegistrationNumber,
        //                ItemName = items.ItemName,
        //                DepartmentName = department.Name,
        //                Quantity = model.Quantity,
        //                Price = model.Price,
        //                Unit = model.Unit,
        //                RequestedBy = model.RequestedBy,
        //                isCaptured = model.isCaptured,
        //                isVerified = model.isVerified,
        //                isApproved = model.isApproved,
        //                isIssued = model.isIssued,
        //                QuantityInStock = item.QuantityInStock,
        //                MechanicName = mechanic.Name,
        //                Note = model.Note,
        //                VerifiedBy = model.VerifiedBy,
        //                //CompanyType = model.CompanyType,
        //                TerminalName = model.TerminalName,
        //                CompanyTypeName = companyType.Name,
        //                DebitCaptured = model.DebitCaptured
        //                //ItemTwoName = itemTwo.ItemName,
        //                //ItemThreeName = itemThree.ItemName,
        //                //ItemFourName = itemFour.ItemName
        //            };

        //        return await Request.AsTracking().ToPagedListAsync(pageNumber, pageSize);
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        public async Task<IPagedList<InventoryRequests>> GetAllDebits(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _RequestRepo.GetAll()
                        // Item => Inventory
                    join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    //join itemTwo in _itemRepo.GetAll() on model.ItemTwoID equals itemTwo.Id
                    //join itemThree in _itemRepo.GetAll() on model.ItemThreeID equals itemThree.Id
                    //join itemFour in _itemRepo.GetAll() on model.ItemFourID equals itemFour.Id
                    // Items => InventoryItem
                    join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                    //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                    join driver in _driverRepo.GetAll() on model.DriverID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                    join mechanic in _mechanicRepo.GetAll() on model.MechanicID equals mechanic.Id
                    join terminal in _terminalRepo.GetAll() on model.TerminalId equals terminal.Id
                    join companyType in _companyTypesRepo.GetAll() on model.CompanyTypeID equals companyType.Id

                    where model.CompanyId == currentUser.CompanyId
                    where model.CreditType == "Debit"
                    where model.IsDeleted != true
                    where model.IsCancelled == false
                    where model.isIssued == true
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    items.ItemName.Contains(searchTerm) ||
                    driver.Name.Contains(searchTerm) ||
                    vehicle.RegistrationNumber.Contains(searchTerm) ||
                    department.Name.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new InventoryRequests
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        CreditType = model.CreditType,
                        //WarehouseName = warehouse.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        DriverName = driver.Name,
                        VehicleRegName = vehicle.RegistrationNumber,
                        ItemName = items.ItemName,
                        DepartmentName = department.Name,
                        Quantity = model.Quantity,
                        Price = model.Price,
                        Unit = model.Unit,
                        RequestedBy = model.RequestedBy,
                        isCaptured = model.isCaptured,
                        isVerified = model.isVerified,
                        isApproved = model.isApproved,
                        isIssued = model.isIssued,
                        QuantityInStock = item.QuantityInStock,
                        MechanicName = mechanic.Name,
                        Note = model.Note,
                        VerifiedBy = model.VerifiedBy,
                        //CompanyType = model.CompanyType,
                        TerminalName = terminal.Name,
                        CompanyTypeName = companyType.Name,
                        DebitCaptured = model.DebitCaptured
                        //ItemTwoName = itemTwo.ItemName,
                        //ItemThreeName = itemThree.ItemName,
                        //ItemFourName = itemFour.ItemName
                    };

                return await Request.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }



    }
}