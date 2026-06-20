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
    public interface IServiceRequestService
    {
        #region Service Request
        Task AddRequest(ServiceRequest model);
        Task<ServiceRequest> GetRequest(int Id);
        Task<IPagedList<ServiceRequest>> GetAllRequest(int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<ServiceRequest>> GetAllRequest(DateModel dateModel, int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<ServiceRequest>> GetCancelledRequest(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateRequest(ServiceRequest model, int Id);
        Task<bool> VerifyRequest(List<int> model);
        Task<bool> ApproveRequest(List<int> model);
        Task<bool> VerifyRequest(ServiceRequest model, int Id);
        Task<bool> ApproveRequest(ServiceRequest model, int Id);
        Task<bool> CancelRequest(ServiceRequest model, int Id);
        Task<bool> IssueRequest(ServiceRequest model, int Id);
        Task<bool> PayRequest(ServiceRequest model, int Id);
        Task DeleteRequest(int Id);
        #endregion

    }
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IRepository<ServiceRequest> _RequestRepo;
        private readonly IRepository<Driver> _driverRepo;
        private readonly IRepository<Warehouse> _warehouseRepo;
        private readonly IRepository<WarehouseBin> _warehouseBinRepo;
        private readonly IRepository<VehicleModel> _vehicleRepo;
        private readonly IRepository<Inventory> _itemRepo;
        private readonly IRepository<InventoryItem> _itemsRepo;
        private readonly IRepository<Department> _departmentRepo;
        private readonly IRepository<Issue> _issueRepo;
        private readonly IRepository<Terminal> _terminalRepo;


        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userSvc;
        
            

        private readonly IMailService _mailSvc;
        private readonly ISMSService _smsSvc;
        private readonly AppConfig _appConfig;


        public ServiceRequestService(

            IRepository<ServiceRequest> RequestRepo,
            IRepository<Warehouse> warehouseRepo,
            IRepository<WarehouseBin> warehouseBinRepo,
            IRepository<Driver> driverRepo,
            IRepository<VehicleModel> vehicleRepo,
            IRepository<Inventory> itemRepo,
            IRepository<InventoryItem> itemsRepo,
            IRepository<Department> departmentRepo,
            IRepository<Issue> issueRepo,
            IRepository<Terminal> terminalRepo,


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
            _issueRepo = issueRepo;
            _terminalRepo = terminalRepo;

            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;

            _mailSvc = mailSvc;
            _smsSvc = smsSvc;
            _appConfig = appConfig.Value;

        }

        public async Task AddRequest(ServiceRequest model)
        {
            //model.VendorName = model.VendorName.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);


            _RequestRepo.Insert(new ServiceRequest
            {
                RequestDate = DateTime.Now,
                ReferenceNumber = model.ReferenceNumber,
                Description = model.Description,
                Quantity = model.Quantity,
                Price = model.Price,
                Unit = model.Unit,
                DepartmentID = model.DepartmentID,
                TerminalId = model.TerminalId,
                isCaptured = true,
                RequestedBy = $"{currentUser.FirstName} {currentUser.LastName}",
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId,
                RequesterEmail = currentUserEmail,
                Note = model.Note,
                IssueId = model.IssueId,
                VAT = model.VAT,
                ImageUrl = model.ImageUrl
            });

            // Send sms and email conataining account details
            string smsMessage = $"A service request have been made. Awaiting your verification";
            //_smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());

            if (currentUserEmail != null)
            {
                var mail = new Mail(_appConfig.AppEmail, "Awaiting Verification!", _appConfig.RequestVerify)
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
                //await _RequestRepo.DeleteAsync(_RequestRepo.FirstOrDefault(x => x.Id == Id));

                var model = _RequestRepo.FirstOrDefault(x => x.Id == Id);
                model.IsDeleted = true;
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<ServiceRequest>> GetAllRequest(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _RequestRepo.GetAll()
                    //join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    //join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                    //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    //join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                    //join driver in _driverRepo.GetAll() on model.VehicleRegID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                    join issue in _issueRepo.GetAll() on model.IssueId equals issue.Id
                    join terminal in _terminalRepo.GetAll() on model.TerminalId equals terminal.Id

                    where model.CompanyId == currentUser.CompanyId
                    where model.IsDeleted != true
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.Description.Contains(searchTerm) ||
                    department.Name.Contains(searchTerm) ||
                    terminal.Name.Contains(searchTerm) ||
                    model.RequestedBy.Contains(searchTerm)
                    //model.VendorName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new ServiceRequest
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        //WarehouseName = warehouse.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        //DriverName = driver.Name,
                        //VehicleRegName = vehicle.VehicleModelTypeCode,
                        //ItemName = items.ItemName,
                        Description = model.Description,
                        DepartmentName = department.Name,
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
                        TerminalName = terminal.Name,
                        Note = model.Note,
                        VerifiedBy = model.VerifiedBy,
                        VAT = model.VAT,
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


        public async Task<IPagedList<ServiceRequest>> GetAllRequest(DateModel dateModel, int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _RequestRepo.GetAll()
                        //join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                        //join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                        //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                        //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                        //join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                        //join driver in _driverRepo.GetAll() on model.VehicleRegID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id
                    join issue in _issueRepo.GetAll() on model.IssueId equals issue.Id
                    join terminal in _terminalRepo.GetAll() on model.TerminalId equals terminal.Id


                    where model.CompanyId == currentUser.CompanyId
                    where model.CreationTime >= dateModel.StartDate && model.CreationTime <= dateModel.EndDate
                    where model.IsDeleted != true
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.Description.Contains(searchTerm) ||
                    department.Name.Contains(searchTerm) ||
                    terminal.Name.Contains(searchTerm) ||
                    model.RequestedBy.Contains(searchTerm)
                    //model.VendorName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new ServiceRequest
                    {
                        Id = model.Id,
                        RequestDate = model.RequestDate,
                        ReferenceNumber = model.ReferenceNumber,
                        //WarehouseName = warehouse.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        //DriverName = driver.Name,
                        //VehicleRegName = vehicle.VehicleModelTypeCode,
                        //ItemName = items.ItemName,
                        Description = model.Description,
                        DepartmentName = department.Name,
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
                        TerminalName = terminal.Name,
                        Note = model.Note,
                        VAT = model.VAT,
                        VerifiedBy = model.VerifiedBy,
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


        public async Task<IPagedList<ServiceRequest>> GetCancelledRequest(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Request =
                    from model in _RequestRepo.GetAll()
                    //join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    //join items in _itemsRepo.GetAll() on item.ItemID equals items.Id
                    //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    //join vehicle in _vehicleRepo.GetAll() on model.VehicleRegID equals vehicle.Id
                    //join driver in _driverRepo.GetAll() on model.VehicleRegID equals driver.Id
                    join department in _departmentRepo.GetAll() on model.DepartmentID equals department.Id

                    where model.CompanyId == currentUser.CompanyId
                    where model.IsDeleted != true
                    where model.IsCancelled == true
                    where string.IsNullOrWhiteSpace(searchTerm)// ||
                    //model.VendorName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new ServiceRequest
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
                        VAT = model.VAT,
                        CancelledBy = model.CancelledBy,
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


        public async Task<ServiceRequest> GetRequest(int Id)
        {
            var model = _RequestRepo.FirstOrDefault(x => x.Id == Id);

            //var vendorType = _vendorTypesRepo.FirstOrDefault(x => x.Id == model.VendorTypeID);


            return new ServiceRequest
            {
                Id = model.Id,
                RequestDate = model.RequestDate,
                ReferenceNumber = model.ReferenceNumber,
                Description = model.Description,
                DepartmentID = model.DepartmentID,
                Quantity = model.Quantity,
                Price = model.Price,
                Unit = model.Unit,
                RequestedBy = model.RequestedBy,
                Note = model.Note,
                IssueId = model.IssueId,
                VAT = model.VAT,
                TerminalId = model.TerminalId,
                ImageUrl = model.ImageUrl
                //WarehouseID = model.WarehouseID,
                //WarehouseBinID = model.WarehouseBinID,
                //DriverID = model.DriverID,
                //DepartmentID = model.DepartmentID,
                //VehicleRegID = model.VehicleRegID,
                //ItemID = model.ItemID,
                //IssueId = model.IssueId,
                //Quantity = model.Quantity,
                //Price = model.Price,
                //Unit = model.Unit,
            };
        }

        public async Task<bool> UpdateRequest(ServiceRequest model, int Id)
        {
            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);

            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);


            Request.RequestDate = DateTime.Now;
            Request.ReferenceNumber = model.ReferenceNumber;
            Request.Description = model.Description;
            Request.DepartmentID = model.DepartmentID;
            Request.Quantity = model.Quantity;
            Request.Price = model.Price;
            Request.Unit = model.Unit;
            Request.IssueId = model.IssueId;
            Request.Note = model.Note;
            Request.VAT = model.VAT;
            Request.TerminalId = model.TerminalId;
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

        public async Task<bool> VerifyRequest(ServiceRequest model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);

            Request.isVerified = true;
            Request.VerifiedDate = DateTime.Now;
            Request.VerifiedBy = $"{currentUser.FirstName} {currentUser.LastName}";

            // Send sms and email conataining account details
            string smsMessage = $"A service request has been verified. Awaiting your approval";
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


        public async Task<bool> ApproveRequest(ServiceRequest model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);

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

        public async Task<bool> CancelRequest(ServiceRequest model, int Id)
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

        public async Task<bool> IssueRequest(ServiceRequest model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);
            //var item = _itemRepo.FirstOrDefault(x => x.Id == Request.ItemID);

            if (Request.isIssued)
            {
                return true;
            }

            Request.isIssued = true;
            Request.IssuedDate = DateTime.Now;
            Request.IssuedBy = $"{currentUser.FirstName} {currentUser.LastName}";
       
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PayRequest(ServiceRequest model, int Id)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var Request = _RequestRepo.FirstOrDefault(x => x.Id == Id);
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
    }
}