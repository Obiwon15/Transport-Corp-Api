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

namespace LME.Business.Services
{
    public interface IInventoryService
    {
        #region Inventory Information
        Task AddInventory(Inventory model);
        Task<Inventory> GetInventory(int Id);
        Task<IPagedList<Inventory>> GetAllInventory(int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<InventoryTracker>> GetAllTracker(int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<Inventory>> GetAllReport(int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<Inventory>> GetAllReport(DateModel dateModel,int pageNumber, int pageSize, string searchTerm);
        Task<IPagedList<Inventory>> GetAllIssuedReport(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateInventory(Inventory model, int Id);
        Task DeleteInventory(int Id);
        #endregion

    }
    public class InventoryService : IInventoryService
    {



        private readonly IRepository<Inventory> _InventoryRepo;
        private readonly IRepository<Warehouse> _warehouseRepo;
        private readonly IRepository<WarehouseBin> _warehouseBinRepo;
        private readonly IRepository<VendorInformation> _vendorRepo;
        private readonly IRepository<InventoryItem> _itemRepo;
        private readonly IRepository<InventoryTracker> _trackerRepo;

        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userSvc;


        public InventoryService(

            IRepository<Inventory> InventoryRepo,
            IRepository<Warehouse> warehouseRepo,
            IRepository<WarehouseBin> warehouseBinRepo,
            IRepository<VendorInformation> vendorRepo,
            IRepository<InventoryItem> itemRepo,
            IRepository<InventoryTracker> trackerRepo,

        IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            IUserService userSvc

            )
        {
            _InventoryRepo = InventoryRepo;
            _warehouseRepo = warehouseRepo;
            _warehouseBinRepo = warehouseBinRepo;
            _vendorRepo = vendorRepo;
            _itemRepo = itemRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;
            _trackerRepo = trackerRepo;

        }

        public async Task AddInventory(Inventory model)
        {
            //model.ItemName = model.ItemName.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);


            _InventoryRepo.Insert(new Inventory
            {
                Code = model.Code,
                CaptureDate = DateTime.Now,
                ItemID = model.ItemID,
                WarehouseID = model.WarehouseID,
                WarehouseBinID = model.WarehouseBinID,
                VendorID = model.VendorID,
                Quantity = model.Quantity,
                Unit = model.Unit,
                Price = model.Price,
                QuantityInStock = model.Quantity,
                QuantityReleased = 0,
                VAT = model.VAT,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId
            });


            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteInventory(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                //await _InventoryRepo.DeleteAsync(_InventoryRepo.FirstOrDefault(x => x.Id == Id));
                var model = _InventoryRepo.FirstOrDefault(x => x.Id == Id);
                model.IsDeleted = true;
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<Inventory>> GetAllInventory(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var tracker = _trackerRepo.GetAll();
                var Inventory =
                    from model in _InventoryRepo.GetAll()
                    join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    join vendor in _vendorRepo.GetAll() on model.VendorID equals vendor.Id
                    //join tracker in _trackerRepo.GetAll() on model.Id equals tracker.InventoryId
                    where model.CompanyId == currentUser.CompanyId
                    where model.IsDeleted != true
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    item.ItemName.Contains(searchTerm) ||
                    warehouseBin.WarehouseBinName.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new Inventory
                    {
                        Id = model.Id,
                        Code = model.Code,
                        CaptureDate = model.CaptureDate,
                        ItemName = item.ItemName,
                        WarehouseName = warehouse.WarehouseName,
                        WarehouseBinName = warehouseBin.WarehouseBinName,
                        VendorName = vendor.VendorName,
                        Quantity = model.Quantity,
                        Unit = model.Unit,
                        Price = model.Price,
                        VAT = model.VAT,
                        QuantityInStock = model.QuantityInStock
                    };
                
                return await Inventory.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<IPagedList<InventoryTracker>> GetAllTracker(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                
                var inventoryTracker =
                    from model in _trackerRepo.GetAll()
                    join inventory in _InventoryRepo.GetAll() on model.InventoryId equals inventory.Id
                    join inventoryItem in _itemRepo.GetAll() on inventory.ItemID equals inventoryItem.Id
                    //from model in _InventoryRepo.GetAll()
                    //join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    //join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    //join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    //join vendor in _vendorRepo.GetAll() on model.VendorID equals vendor.Id
                    //join tracker in _trackerRepo.GetAll() on model.Id equals tracker.InventoryId
                    where model.CompanyId == currentUser.CompanyId
                    where model.IsDeleted != true
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    inventoryItem.ItemName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new InventoryTracker
                    {
                        Id = model.Id,
                        //Code = inventory.Code,
                        //CaptureDate = model.CaptureDate,
                        ItemName = inventoryItem.ItemName,
                        //WarehouseName = inventory.wa.WarehouseName,
                        //WarehouseBinName = warehouseBin.WarehouseBinName,
                        //VendorName = vendor.VendorName,
                        IncreasedQuantity = model.IncreasedQuantity,
                        IncreasedBy = model.IncreasedBy,
                        NewPrice = model.NewPrice,
                        CreationTime = model.CreationTime
                        //Unit = model.Unit,
                        //Price = model.Price,
                        //VAT = model.VAT,
                        //QuantityInStock = model.QuantityInStock
                    };

                return await inventoryTracker.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public async Task<IPagedList<Inventory>> GetAllReport(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {

                var Inventory =
                    from model in _InventoryRepo.GetAll()
                    join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    //join vendor in _vendorRepo.GetAll() on model.VendorID equals vendor.Id
                    where model.CompanyId == currentUser.CompanyId
                    where model.IsDeleted != true
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    item.ItemName.Contains(searchTerm) ||
                    warehouseBin.WarehouseBinName.Contains(searchTerm)
                    orderby item.ItemName descending

                    select new Inventory
                    {
                        Id = model.Id,
                        Code = model.Code,
                        CaptureDate = model.CaptureDate,
                        ItemName = item.ItemName,
                        WarehouseName = warehouse.WarehouseName,
                        WarehouseBinName = warehouseBin.WarehouseBinName,
                        //VendorName = vendor.VendorName,
                        Quantity = model.QuantityInStock + model.QuantityReleased,
                        Unit = model.Unit,
                        Price = model.Price,
                        VAT = model.VAT,
                        QuantityInStock = model.QuantityInStock,
                        QuantityReleased = model.QuantityReleased
                    };

                return await Inventory.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<IPagedList<Inventory>> GetAllReport(DateModel dateModel, int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {

                var Inventory =
                    from model in _InventoryRepo.GetAll()
                    join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    join vendor in _vendorRepo.GetAll() on model.VendorID equals vendor.Id

                    where model.CompanyId == currentUser.CompanyId
                    where model.CaptureDate >= dateModel.StartDate && model.CaptureDate <= dateModel.EndDate
                    where model.IsDeleted != true
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    item.ItemName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby item.ItemName descending

                    select new Inventory
                    {
                        Id = model.Id,
                        Code = model.Code,
                        CaptureDate = model.CaptureDate,
                        ItemName = item.ItemName,
                        WarehouseName = warehouse.WarehouseName,
                        WarehouseBinName = warehouseBin.WarehouseBinName,
                        VendorName = vendor.VendorName,
                        Quantity = model.Quantity,
                        Unit = model.Unit,
                        Price = model.Price,
                        VAT = model.VAT,
                        QuantityInStock = model.QuantityInStock,
                        QuantityReleased = model.QuantityReleased
                    };

                return await Inventory.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<IPagedList<Inventory>> GetAllIssuedReport(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {

                var Inventory =
                    from model in _InventoryRepo.GetAll()
                    join item in _itemRepo.GetAll() on model.ItemID equals item.Id
                    join warehouse in _warehouseRepo.GetAll() on model.WarehouseID equals warehouse.Id
                    join warehouseBin in _warehouseBinRepo.GetAll() on model.WarehouseBinID equals warehouseBin.Id
                    join vendor in _vendorRepo.GetAll() on model.VendorID equals vendor.Id
                    where model.CompanyId == currentUser.CompanyId
                    where model.QuantityReleased > 0
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    item.ItemName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new Inventory
                    {
                        Id = model.Id,
                        Code = model.Code,
                        CaptureDate = model.CaptureDate,
                        ItemName = item.ItemName,
                        WarehouseName = warehouse.WarehouseName,
                        WarehouseBinName = warehouseBin.WarehouseBinName,
                        VendorName = vendor.VendorName,
                        Quantity = model.Quantity,
                        Unit = model.Unit,
                        Price = model.Price,
                        VAT = model.VAT,
                        QuantityInStock = model.QuantityInStock
                    };

                return await Inventory.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<Inventory> GetInventory(int Id)
        {
            var model = _InventoryRepo.FirstOrDefault(x => x.Id == Id);

            
            return new Inventory
            {
                Id = model.Id,
                Code = model.Code,
                CaptureDate = model.CaptureDate,
                ItemID = model.ItemID,
                WarehouseID = model.WarehouseID,
                WarehouseBinID = model.WarehouseBinID,
                VendorID = model.VendorID,
                Quantity = model.Quantity,
                Unit = model.Unit,
                Price = model.Price,
                VAT = model.VAT
            };
        }

        public async Task<bool> UpdateInventory(Inventory model, int Id)
        {
            var Inventory = _InventoryRepo.FirstOrDefault(x => x.Id == Id);
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            Inventory.Code = model.Code;
            Inventory.CaptureDate = model.CaptureDate;
            Inventory.ItemID = model.ItemID;
            Inventory.WarehouseID = model.WarehouseID;
            Inventory.WarehouseBinID = model.WarehouseBinID;
            Inventory.VendorID = model.VendorID;
            Inventory.Quantity = model.Quantity;
            Inventory.Unit = model.Unit;
            Inventory.Price = model.Price;
            Inventory.VAT = model.VAT;
            Inventory.QuantityInStock = Inventory.QuantityInStock + model.IncreasedQuantity;

            _trackerRepo.Insert(new InventoryTracker
            {
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId,
                IncreasedQuantity = model.IncreasedQuantity,
                IncreasedBy = $"{currentUser.FirstName} {currentUser.LastName}",
                InventoryId = model.Id,
                NewPrice = model.NewPrice,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
            });

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

    }
}