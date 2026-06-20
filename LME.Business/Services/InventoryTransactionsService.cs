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
    public interface IInventoryTransactionsService
    {
       
        #region Inventory Recieved Header
        Task AddInventoryReceivedHeader(InventoryReceivedHeader model);
        Task<InventoryReceivedHeader> GetInventoryReceivedHeader(Guid Id);
        Task<IPagedList<InventoryReceivedHeader>> GetAllInventoryReceivedHeader(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateInventoryReceivedHeader(InventoryReceivedHeader model, Guid Id);
        Task DeleteInventoryReceivedHeader(Guid Id);
        #endregion

        #region Inventory Received Detail
        Task AddInventoryReceivedDetail(InventoryReceivedDetail model);
        Task<InventoryReceivedDetail> GetInventoryReceivedDetail(int Id);
        Task<IPagedList<InventoryReceivedDetail>> GetAllInventoryReceivedDetail(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateInventoryReceivedDetail(InventoryReceivedDetail model, int Id);
        Task DeleteInventoryReceivedDetail(int Id);
        #endregion


    }
    public class InventoryTransactionsService : IInventoryTransactionsService
    {

        
        private readonly IRepository<InventoryReceivedHeader, Guid> _InventoryReceivedHeaderRepo;
        private readonly IRepository<InventoryReceivedDetail> _InventoryReceivedDetailRepo;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        
        private readonly IUserService _userSvc;
        public InventoryTransactionsService(
          
             IRepository<InventoryReceivedHeader, Guid> InventoryReceivedHeaderRepo,
            IRepository<InventoryReceivedDetail> InventoryReceivedDetailRepo,
            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            IUserService userSvc
            )
        {
            _InventoryReceivedDetailRepo = InventoryReceivedDetailRepo;
            _InventoryReceivedHeaderRepo = InventoryReceivedHeaderRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;
        }


        #region Inventory Recieved Header
        public async Task AddInventoryReceivedHeader(InventoryReceivedHeader model)
        {
            //model.InventoryReceivedHeaderDescription = model.InventoryReceivedHeaderDescription.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);


            _InventoryReceivedHeaderRepo.Insert(new InventoryReceivedHeader
            {
                AdjustmentTypeID = model.AdjustmentTypeID,
                TransactionDate = model.TransactionDate,
                WarehouseID = model.WarehouseID,
                WarehouseBinID = model.WarehouseBinID,
                Notes = model.Notes,
                Void = model.Void,
                Captured = model.Captured,
                Verified = model.Verified,
                VerifiedBy = model.VerifiedBy,
                VerifiedDate = model.VerifiedDate,
                Issued = model.Issued,
                IssuedBy = model.IssuedBy,
                IssuedDate = model.IssuedDate,
                Approved = model.Approved,
                ApprovedBy = model.ApprovedBy,
                ApprovedDate = model.ApprovedDate,
                Posted = model.Posted,
                PostedBy = model.PostedBy,
                PostedDate = model.PostedDate,
                BatchControlNumber = model.BatchControlNumber,
                BatchControlTotal = model.BatchControlTotal,
                Signature = model.Signature,
                SignaturePassword = model.SignaturePassword,
                SupervisorSignature = model.SupervisorSignature,
                ManagerSignature = model.ManagerSignature,
                Currency = model.Currency,
                CurrencyExchangeRate = model.CurrencyExchangeRate,
                Reference = model.Reference,
                WarehouseCustomerID = model.WarehouseCustomerID,
                DeliveryNote = model.DeliveryNote,
                SiteNumber = model.SiteNumber,
                VehicleRegistration = model.VehicleRegistration,
                DriversId = model.DriversId,
                FromCompanyID = model.FromCompanyID,
                FromWarehouseID = model.FromWarehouseID,
                FromWarehouseBinID = model.FromWarehouseBinID,
                InventoryIssueTransferID = model.InventoryIssueTransferID,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId
            });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteInventoryReceivedHeader(Guid Id)
        {
            try
            {
                if (Id == null) { return; }
                await _InventoryReceivedHeaderRepo.DeleteAsync(_InventoryReceivedHeaderRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<InventoryReceivedHeader>> GetAllInventoryReceivedHeader(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {
                var InventoryReceivedHeader =
                    from model in _InventoryReceivedHeaderRepo.GetAll()
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.VehicleRegistration.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new InventoryReceivedHeader
                    {
                        Id = model.Id,
                        AdjustmentTypeID = model.AdjustmentTypeID,
                        TransactionDate = model.TransactionDate,
                        WarehouseID = model.WarehouseID,
                        WarehouseBinID = model.WarehouseBinID,
                        Notes = model.Notes,
                        Void = model.Void,
                        Captured = model.Captured,
                        Verified = model.Verified,
                        VerifiedBy = model.VerifiedBy,
                        VerifiedDate = model.VerifiedDate,
                        Issued = model.Issued,
                        IssuedBy = model.IssuedBy,
                        IssuedDate = model.IssuedDate,
                        Approved = model.Approved,
                        ApprovedBy = model.ApprovedBy,
                        ApprovedDate = model.ApprovedDate,
                        Posted = model.Posted,
                        PostedBy = model.PostedBy,
                        PostedDate = model.PostedDate,
                        BatchControlNumber = model.BatchControlNumber,
                        BatchControlTotal = model.BatchControlTotal,
                        Signature = model.Signature,
                        SignaturePassword = model.SignaturePassword,
                        SupervisorSignature = model.SupervisorSignature,
                        ManagerSignature = model.ManagerSignature,
                        Currency = model.Currency,
                        CurrencyExchangeRate = model.CurrencyExchangeRate,
                        Reference = model.Reference,
                        WarehouseCustomerID = model.WarehouseCustomerID,
                        DeliveryNote = model.DeliveryNote,
                        SiteNumber = model.SiteNumber,
                        VehicleRegistration = model.VehicleRegistration,
                        DriversId = model.DriversId,
                        FromCompanyID = model.FromCompanyID,
                        FromWarehouseID = model.FromWarehouseID,
                        FromWarehouseBinID = model.FromWarehouseBinID,
                        InventoryIssueTransferID = model.InventoryIssueTransferID,
                    };

                return await InventoryReceivedHeader.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

       
        public async Task<InventoryReceivedHeader> GetInventoryReceivedHeader(Guid Id)
        {
            var model = _InventoryReceivedHeaderRepo.FirstOrDefault(x => x.Id == Id);

            return new InventoryReceivedHeader
            {
                Id = model.Id,
                AdjustmentTypeID = model.AdjustmentTypeID,
                TransactionDate = model.TransactionDate,
                WarehouseID = model.WarehouseID,
                WarehouseBinID = model.WarehouseBinID,
                Notes = model.Notes,
                Void = model.Void,
                Captured = model.Captured,
                Verified = model.Verified,
                VerifiedBy = model.VerifiedBy,
                VerifiedDate = model.VerifiedDate,
                Issued = model.Issued,
                IssuedBy = model.IssuedBy,
                IssuedDate = model.IssuedDate,
                Approved = model.Approved,
                ApprovedBy = model.ApprovedBy,
                ApprovedDate = model.ApprovedDate,
                Posted = model.Posted,
                PostedBy = model.PostedBy,
                PostedDate = model.PostedDate,
                BatchControlNumber = model.BatchControlNumber,
                BatchControlTotal = model.BatchControlTotal,
                Signature = model.Signature,
                SignaturePassword = model.SignaturePassword,
                SupervisorSignature = model.SupervisorSignature,
                ManagerSignature = model.ManagerSignature,
                Currency = model.Currency,
                CurrencyExchangeRate = model.CurrencyExchangeRate,
                Reference = model.Reference,
                WarehouseCustomerID = model.WarehouseCustomerID,
                DeliveryNote = model.DeliveryNote,
                SiteNumber = model.SiteNumber,
                VehicleRegistration = model.VehicleRegistration,
                DriversId = model.DriversId,
                FromCompanyID = model.FromCompanyID,
                FromWarehouseID = model.FromWarehouseID,
                FromWarehouseBinID = model.FromWarehouseBinID,
                InventoryIssueTransferID = model.InventoryIssueTransferID,
            };
        }


        public async Task<bool> UpdateInventoryReceivedHeader(InventoryReceivedHeader model, Guid Id)
        {
            var InventoryReceivedHeader = _InventoryReceivedHeaderRepo.FirstOrDefault(x => x.Id == Id);

            //InventoryReceivedHeader.Id = model.Id;
            InventoryReceivedHeader.AdjustmentTypeID = model.AdjustmentTypeID;
            InventoryReceivedHeader.TransactionDate = model.TransactionDate;
            InventoryReceivedHeader.WarehouseID = model.WarehouseID;
            InventoryReceivedHeader.WarehouseBinID = model.WarehouseBinID;
            InventoryReceivedHeader.Notes = model.Notes;
            InventoryReceivedHeader.Void = model.Void;
            InventoryReceivedHeader.Captured = model.Captured;
            InventoryReceivedHeader.Verified = model.Verified;
            InventoryReceivedHeader.VerifiedBy = model.VerifiedBy;
            InventoryReceivedHeader.VerifiedDate = model.VerifiedDate;
            InventoryReceivedHeader.Issued = model.Issued;
            InventoryReceivedHeader.IssuedBy = model.IssuedBy;
            InventoryReceivedHeader.IssuedDate = model.IssuedDate;
            InventoryReceivedHeader.Approved = model.Approved;
            InventoryReceivedHeader.ApprovedBy = model.ApprovedBy;
            InventoryReceivedHeader.ApprovedDate = model.ApprovedDate;
            InventoryReceivedHeader.Posted = model.Posted;
            InventoryReceivedHeader.PostedBy = model.PostedBy;
            InventoryReceivedHeader.PostedDate = model.PostedDate;
            InventoryReceivedHeader.BatchControlNumber = model.BatchControlNumber;
            InventoryReceivedHeader.BatchControlTotal = model.BatchControlTotal;
            InventoryReceivedHeader.Signature = model.Signature;
            InventoryReceivedHeader.SignaturePassword = model.SignaturePassword;
            InventoryReceivedHeader.SupervisorSignature = model.SupervisorSignature;
            InventoryReceivedHeader.ManagerSignature = model.ManagerSignature;
            InventoryReceivedHeader.Currency = model.Currency;
            InventoryReceivedHeader.CurrencyExchangeRate = model.CurrencyExchangeRate;
            InventoryReceivedHeader.Reference = model.Reference;
            InventoryReceivedHeader.WarehouseCustomerID = model.WarehouseCustomerID;
            InventoryReceivedHeader.DeliveryNote = model.DeliveryNote;
            InventoryReceivedHeader.SiteNumber = model.SiteNumber;
            InventoryReceivedHeader.VehicleRegistration = model.VehicleRegistration;
            InventoryReceivedHeader.DriversId = model.DriversId;
            InventoryReceivedHeader.FromCompanyID = model.FromCompanyID;
            InventoryReceivedHeader.FromWarehouseID = model.FromWarehouseID;
            InventoryReceivedHeader.FromWarehouseBinID = model.FromWarehouseBinID;
            InventoryReceivedHeader.InventoryIssueTransferID = model.InventoryIssueTransferID;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion

        #region Inventory Received Detail
        public async Task AddInventoryReceivedDetail(InventoryReceivedDetail model)
        {
            //model.InventoryReceivedDetailDescription = model.InventoryReceivedDetailDescription.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);



            _InventoryReceivedDetailRepo.Insert(new InventoryReceivedDetail
            {
                InventoryReceivedID = model.InventoryReceivedID,
                ItemID = model.ItemID,
                Description = model.Description,
                RequestedQty = model.RequestedQty,
                WarehouseID = model.WarehouseID,
                WarehouseBinID = model.WarehouseBinID,
                ToWarehouseID = model.ToWarehouseID,
                ToWarehouseBinID = model.ToWarehouseBinID,
                GLExpenseAccount = model.GLExpenseAccount,
                ItemValue = model.ItemValue,
                CostMethod = model.CostMethod,
                ProjectID = model.ProjectID,
                ItemCost = model.ItemCost,
                GLAnalysisType1 = model.GLAnalysisType1,
                GLAnalysisType2 = model.GLAnalysisType2,
                AssetID = model.AssetID,
                PONumber = model.PONumber,
                ItemUPCCode = model.ItemUPCCode,
                ReceivedQty = model.ReceivedQty,
                InventoryTransferID = model.InventoryTransferID,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId
            });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteInventoryReceivedDetail(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _InventoryReceivedDetailRepo.DeleteAsync(_InventoryReceivedDetailRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<InventoryReceivedDetail>> GetAllInventoryReceivedDetail(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {
                var InventoryReceivedDetail =
                    from model in _InventoryReceivedDetailRepo.GetAll()
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.Description.Contains(searchTerm)// ||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new InventoryReceivedDetail
                    {
                        Id = model.Id,
                        InventoryReceivedID = model.InventoryReceivedID,
                        ItemID = model.ItemID,
                        Description = model.Description,
                        RequestedQty = model.RequestedQty,
                        WarehouseID = model.WarehouseID,
                        WarehouseBinID = model.WarehouseBinID,
                        ToWarehouseID = model.ToWarehouseID,
                        ToWarehouseBinID = model.ToWarehouseBinID,
                        GLExpenseAccount = model.GLExpenseAccount,
                        ItemValue = model.ItemValue,
                        CostMethod = model.CostMethod,
                        ProjectID = model.ProjectID,
                        ItemCost = model.ItemCost,
                        GLAnalysisType1 = model.GLAnalysisType1,
                        GLAnalysisType2 = model.GLAnalysisType2,
                        AssetID = model.AssetID,
                        PONumber = model.PONumber,
                        ItemUPCCode = model.ItemUPCCode,
                        ReceivedQty = model.ReceivedQty,
                        InventoryTransferID = model.InventoryTransferID,
                    };

                return await InventoryReceivedDetail.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<InventoryReceivedDetail> GetInventoryReceivedDetail(int Id)
        {
            var model = _InventoryReceivedDetailRepo.FirstOrDefault(x => x.Id == Id);

            return new InventoryReceivedDetail
            {
                Id = model.Id,
                InventoryReceivedID = model.InventoryReceivedID,
                ItemID = model.ItemID,
                Description = model.Description,
                RequestedQty = model.RequestedQty,
                WarehouseID = model.WarehouseID,
                WarehouseBinID = model.WarehouseBinID,
                ToWarehouseID = model.ToWarehouseID,
                ToWarehouseBinID = model.ToWarehouseBinID,
                GLExpenseAccount = model.GLExpenseAccount,
                ItemValue = model.ItemValue,
                CostMethod = model.CostMethod,
                ProjectID = model.ProjectID,
                ItemCost = model.ItemCost,
                GLAnalysisType1 = model.GLAnalysisType1,
                GLAnalysisType2 = model.GLAnalysisType2,
                AssetID = model.AssetID,
                PONumber = model.PONumber,
                ItemUPCCode = model.ItemUPCCode,
                ReceivedQty = model.ReceivedQty,
                InventoryTransferID = model.InventoryTransferID,
            };
        }


        public async Task<bool> UpdateInventoryReceivedDetail(InventoryReceivedDetail model, int Id)
        {
            var InventoryReceivedDetail = _InventoryReceivedDetailRepo.FirstOrDefault(x => x.Id == Id);

            //InventoryReceivedDetail.Id = model.Id;
            InventoryReceivedDetail.InventoryReceivedID = model.InventoryReceivedID;
            InventoryReceivedDetail.ItemID = model.ItemID;
            InventoryReceivedDetail.Description = model.Description;
            InventoryReceivedDetail.RequestedQty = model.RequestedQty;
            InventoryReceivedDetail.WarehouseID = model.WarehouseID;
            InventoryReceivedDetail.WarehouseBinID = model.WarehouseBinID;
            InventoryReceivedDetail.ToWarehouseID = model.ToWarehouseID;
            InventoryReceivedDetail.ToWarehouseBinID = model.ToWarehouseBinID;
            InventoryReceivedDetail.GLExpenseAccount = model.GLExpenseAccount;
            InventoryReceivedDetail.ItemValue = model.ItemValue;
            InventoryReceivedDetail.CostMethod = model.CostMethod;
            InventoryReceivedDetail.ProjectID = model.ProjectID;
            InventoryReceivedDetail.ItemCost = model.ItemCost;
            InventoryReceivedDetail.GLAnalysisType1 = model.GLAnalysisType1;
            InventoryReceivedDetail.GLAnalysisType2 = model.GLAnalysisType2;
            InventoryReceivedDetail.AssetID = model.AssetID;
            InventoryReceivedDetail.PONumber = model.PONumber;
            InventoryReceivedDetail.ItemUPCCode = model.ItemUPCCode;
            InventoryReceivedDetail.ReceivedQty = model.ReceivedQty;
            InventoryReceivedDetail.InventoryTransferID = model.InventoryTransferID;


            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion

    }
}