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
    public interface ICustomerInformationService
    {
        #region Customer Information
        Task AddCustomerInfo(CustomerInformation model);
        Task<CustomerInformation> GetCustomerInfo(int Id);
        Task<IPagedList<CustomerInformation>> GetAllCustomerInfo(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateCustomerInfo(CustomerInformation model, int Id);
        Task DeleteCustomerInfo(int Id);
        #endregion

    }
    public class CustomerInformationService : ICustomerInformationService
    {

        private readonly IRepository<CustomerInformation> _CustomerInfoRepo;

        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userSvc;


        public CustomerInformationService(

             IRepository<CustomerInformation> CustomerInfoRepo,
            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            IUserService userSvc

            )
        {
            _CustomerInfoRepo = CustomerInfoRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;

        }

        public async Task AddCustomerInfo(CustomerInformation model)
        {
            model.CustomerName = model.CustomerName.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);


            _CustomerInfoRepo.Insert(new CustomerInformation
            {
                CustomerName = model.CustomerName,
                AccountStatus = model.AccountStatus,
                CustomerAddress1 = model.CustomerAddress1,
                CustomerAddress2 = model.CustomerAddress2,
                CustomerAddress3 = model.CustomerAddress3,
                CustomerCity = model.CustomerCity,
                CustomerState = model.CustomerState,
                CustomerZip = model.CustomerZip,
                CustomerCountry = model.CustomerCountry,
                CustomerPhone = model.CustomerPhone,
                CustomerFax = model.CustomerFax,
                CustomerEmail = model.CustomerEmail,
                CustomerWebPage = model.CustomerWebPage,
                CustomerFirstName = model.CustomerFirstName,
                CustomerLastName = model.CustomerLastName,
                CustomerSalutation = model.CustomerSalutation,
                CustomerTypeID = model.CustomerTypeID,
                TaxIDNo = model.TaxIDNo,
                VATTaxIDNumber = model.VATTaxIDNumber,
                VatTaxOtherNumber = model.VatTaxOtherNumber,
                CurrencyID = model.CurrencyID,
                GLSalesAccount = model.GLSalesAccount,
                TermsID = model.TermsID,
                TermsStart = model.TermsStart,
                TaxGroupID = model.TaxGroupID,
                PriceMatrix = model.PriceMatrix,
                PriceMatrixCurrent = model.PriceMatrixCurrent,
                CreditRating = model.CreditRating,

                CreditLimit = model.CreditLimit,
                CreditComments = model.CreditComments,
                PaymentDay = model.PaymentDay,
                ApprovalDate = model.ApprovalDate,
                CustomerSince = model.CustomerSince,
                SendCreditMemos = model.SendCreditMemos,
                SendDebitMemos = model.SendDebitMemos,
                Statements = model.Statements,
                StatementCycleCode = model.StatementCycleCode,
                CustomerSpecialInstructions = model.CustomerSpecialInstructions,
                CustomerShipToId = model.CustomerShipToId,
                CustomerShipForId = model.CustomerShipForId,
                ShipMethodID = model.ShipMethodID,
                WarehouseID = model.WarehouseID,

                WarehouseGLAccount = model.WarehouseGLAccount,
                Approved = model.Approved,
                ApprovedBy = model.ApprovedBy,
                ApprovedDate = model.ApprovedDate,

                ReferedBy = model.ReferedBy,
                ReferedDate = model.ReferedDate,
                ReferalURL = model.ReferalURL,
                AccountBalance = model.AccountBalance,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId
            });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteCustomerInfo(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _CustomerInfoRepo.DeleteAsync(_CustomerInfoRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<CustomerInformation>> GetAllCustomerInfo(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {
                var CustomerInfo =
                    from model in _CustomerInfoRepo.GetAll()
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.CustomerName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new CustomerInformation
                    {
                        Id = model.Id,
                        CustomerName = model.CustomerName,
                        AccountStatus = model.AccountStatus,
                        CustomerAddress1 = model.CustomerAddress1,
                        CustomerAddress2 = model.CustomerAddress2,
                        CustomerAddress3 = model.CustomerAddress3,
                        CustomerCity = model.CustomerCity,
                        CustomerState = model.CustomerState,
                        CustomerZip = model.CustomerZip,
                        CustomerCountry = model.CustomerCountry,
                        CustomerPhone = model.CustomerPhone,
                        CustomerFax = model.CustomerFax,
                        CustomerEmail = model.CustomerEmail,
                        CustomerWebPage = model.CustomerWebPage,
                        CustomerFirstName = model.CustomerFirstName,
                        CustomerLastName = model.CustomerLastName,
                        CustomerSalutation = model.CustomerSalutation,
                        CustomerTypeID = model.CustomerTypeID,
                        TaxIDNo = model.TaxIDNo,
                        VATTaxIDNumber = model.VATTaxIDNumber,
                        VatTaxOtherNumber = model.VatTaxOtherNumber,
                        CurrencyID = model.CurrencyID,
                        GLSalesAccount = model.GLSalesAccount,
                        TermsID = model.TermsID,
                        TermsStart = model.TermsStart,
                        TaxGroupID = model.TaxGroupID,
                        PriceMatrix = model.PriceMatrix,
                        PriceMatrixCurrent = model.PriceMatrixCurrent,
                        CreditRating = model.CreditRating,

                        CreditLimit = model.CreditLimit,
                        CreditComments = model.CreditComments,
                        PaymentDay = model.PaymentDay,
                        ApprovalDate = model.ApprovalDate,
                        CustomerSince = model.CustomerSince,
                        SendCreditMemos = model.SendCreditMemos,
                        SendDebitMemos = model.SendDebitMemos,
                        Statements = model.Statements,
                        StatementCycleCode = model.StatementCycleCode,
                        CustomerSpecialInstructions = model.CustomerSpecialInstructions,
                        CustomerShipToId = model.CustomerShipToId,
                        CustomerShipForId = model.CustomerShipForId,
                        ShipMethodID = model.ShipMethodID,
                        WarehouseID = model.WarehouseID,

                        WarehouseGLAccount = model.WarehouseGLAccount,
                        Approved = model.Approved,
                        ApprovedBy = model.ApprovedBy,
                        ApprovedDate = model.ApprovedDate,

                        ReferedBy = model.ReferedBy,
                        ReferedDate = model.ReferedDate,
                        ReferalURL = model.ReferalURL,
                        AccountBalance = model.AccountBalance,

                    };

                return await CustomerInfo.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<CustomerInformation> GetCustomerInfo(int Id)
        {
            var model = _CustomerInfoRepo.FirstOrDefault(x => x.Id == Id);


            return new CustomerInformation
            {
                Id = model.Id,
                CustomerName = model.CustomerName,
                AccountStatus = model.AccountStatus,
                CustomerAddress1 = model.CustomerAddress1,
                CustomerAddress2 = model.CustomerAddress2,
                CustomerAddress3 = model.CustomerAddress3,
                CustomerCity = model.CustomerCity,
                CustomerState = model.CustomerState,
                CustomerZip = model.CustomerZip,
                CustomerCountry = model.CustomerCountry,
                CustomerPhone = model.CustomerPhone,
                CustomerFax = model.CustomerFax,
                CustomerEmail = model.CustomerEmail,
                CustomerWebPage = model.CustomerWebPage,
                CustomerFirstName = model.CustomerFirstName,
                CustomerLastName = model.CustomerLastName,
                CustomerSalutation = model.CustomerSalutation,
                CustomerTypeID = model.CustomerTypeID,
                TaxIDNo = model.TaxIDNo,
                VATTaxIDNumber = model.VATTaxIDNumber,
                VatTaxOtherNumber = model.VatTaxOtherNumber,
                CurrencyID = model.CurrencyID,
                GLSalesAccount = model.GLSalesAccount,
                TermsID = model.TermsID,
                TermsStart = model.TermsStart,
                TaxGroupID = model.TaxGroupID,
                PriceMatrix = model.PriceMatrix,
                PriceMatrixCurrent = model.PriceMatrixCurrent,
                CreditRating = model.CreditRating,
                CreditLimit = model.CreditLimit,
                CreditComments = model.CreditComments,
                PaymentDay = model.PaymentDay,
                ApprovalDate = model.ApprovalDate,
                CustomerSince = model.CustomerSince,
                SendCreditMemos = model.SendCreditMemos,
                SendDebitMemos = model.SendDebitMemos,
                Statements = model.Statements,
                StatementCycleCode = model.StatementCycleCode,
                CustomerSpecialInstructions = model.CustomerSpecialInstructions,
                CustomerShipToId = model.CustomerShipToId,
                CustomerShipForId = model.CustomerShipForId,
                ShipMethodID = model.ShipMethodID,
                WarehouseID = model.WarehouseID,
                WarehouseGLAccount = model.WarehouseGLAccount,
                Approved = model.Approved,
                ApprovedBy = model.ApprovedBy,
                ApprovedDate = model.ApprovedDate,
                ReferedBy = model.ReferedBy,
                ReferedDate = model.ReferedDate,
                ReferalURL = model.ReferalURL,
                AccountBalance = model.AccountBalance,
            };
        }

        public async Task<bool> UpdateCustomerInfo(CustomerInformation model, int Id)
        {
            var CustomerInfo = _CustomerInfoRepo.FirstOrDefault(x => x.Id == Id);

            CustomerInfo.CustomerName = model.CustomerName;
            CustomerInfo.AccountStatus = model.AccountStatus;
            CustomerInfo.CustomerAddress1 = model.CustomerAddress1;
            CustomerInfo.CustomerAddress2 = model.CustomerAddress2;
            CustomerInfo.CustomerAddress3 = model.CustomerAddress3;
            CustomerInfo.CustomerCity = model.CustomerCity;
            CustomerInfo.CustomerState = model.CustomerState;
            CustomerInfo.CustomerZip = model.CustomerZip;
            CustomerInfo.CustomerCountry = model.CustomerCountry;
            CustomerInfo.CustomerPhone = model.CustomerPhone;
            CustomerInfo.CustomerFax = model.CustomerFax;
            CustomerInfo.CustomerEmail = model.CustomerEmail;
            CustomerInfo.CustomerWebPage = model.CustomerWebPage;
            CustomerInfo.CustomerFirstName = model.CustomerFirstName;
            CustomerInfo.CustomerLastName = model.CustomerLastName;
            CustomerInfo.CustomerSalutation = model.CustomerSalutation;
            CustomerInfo.CustomerTypeID = model.CustomerTypeID;
            CustomerInfo.TaxIDNo = model.TaxIDNo;
            CustomerInfo.VATTaxIDNumber = model.VATTaxIDNumber;
            CustomerInfo.VatTaxOtherNumber = model.VatTaxOtherNumber;
            CustomerInfo.CurrencyID = model.CurrencyID;
            CustomerInfo.GLSalesAccount = model.GLSalesAccount;
            CustomerInfo.TermsID = model.TermsID;
            CustomerInfo.TermsStart = model.TermsStart;
            CustomerInfo.TaxGroupID = model.TaxGroupID;
            CustomerInfo.PriceMatrix = model.PriceMatrix;
            CustomerInfo.PriceMatrixCurrent = model.PriceMatrixCurrent;
            CustomerInfo.CreditRating = model.CreditRating;
            CustomerInfo.CreditLimit = model.CreditLimit;
            CustomerInfo.CreditComments = model.CreditComments;
            CustomerInfo.PaymentDay = model.PaymentDay;
            CustomerInfo.ApprovalDate = model.ApprovalDate;
            CustomerInfo.CustomerSince = model.CustomerSince;
            CustomerInfo.SendCreditMemos = model.SendCreditMemos;
            CustomerInfo.SendDebitMemos = model.SendDebitMemos;
            CustomerInfo.Statements = model.Statements;
            CustomerInfo.StatementCycleCode = model.StatementCycleCode;
            CustomerInfo.CustomerSpecialInstructions = model.CustomerSpecialInstructions;
            CustomerInfo.CustomerShipToId = model.CustomerShipToId;
            CustomerInfo.CustomerShipForId = model.CustomerShipForId;
            CustomerInfo.ShipMethodID = model.ShipMethodID;
            CustomerInfo.WarehouseID = model.WarehouseID;
            CustomerInfo.WarehouseGLAccount = model.WarehouseGLAccount;
            CustomerInfo.Approved = model.Approved;
            CustomerInfo.ApprovedBy = model.ApprovedBy;
            CustomerInfo.ApprovedDate = model.ApprovedDate;
            CustomerInfo.ReferedBy = model.ReferedBy;
            CustomerInfo.ReferedDate = model.ReferedDate;
            CustomerInfo.ReferalURL = model.ReferalURL;
            CustomerInfo.AccountBalance = model.AccountBalance;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

    }
}