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
    public interface IVendorInformationService
    {
        #region Vendor Information
        Task AddVendorInfo(VendorInformation model);
        Task<VendorInformation> GetVendorInfo(int Id);
        Task<IPagedList<VendorInformation>> GetAllVendorInfo(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateVendorInfo(VendorInformation model, int Id);
        Task DeleteVendorInfo(int Id);
        #endregion

    }
    public class VendorInformationService : IVendorInformationService
    {



        private readonly IRepository<VendorInformation> _vendorInfoRepo;
        private readonly IRepository<VendorTypes> _vendorTypesRepo;

        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userSvc;


        public VendorInformationService(

            IRepository<VendorInformation> vendorInfoRepo,
            IRepository<VendorTypes> vendorTypesRepo,

            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            IUserService userSvc

            )
        {
            _vendorInfoRepo = vendorInfoRepo;
            _vendorTypesRepo = vendorTypesRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;

        }

        public async Task AddVendorInfo(VendorInformation model)
        {
            model.VendorName = model.VendorName.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);


            _vendorInfoRepo.Insert(new VendorInformation
            {
                VendorName = model.VendorName,
                AccountStatus = model.AccountStatus,
                VendorAddress1 = model.VendorAddress1,
                VendorAddress2 = model.VendorAddress2,
                VendorAddress3 = model.VendorAddress3,
                VendorCity = model.VendorCity,
                VendorState = model.VendorState,
                VendorZip = model.VendorZip,
                VendorCountry = model.VendorCountry,
                VendorPhone = model.VendorPhone,
                VendorFax = model.VendorFax,
                VendorWebPage = model.VendorWebPage,
                VendorTypeID = model.VendorTypeID,
                Note = model.Note,
                AccountNumber = model.AccountNumber,
                ContactID = model.ContactID,
                WarehouseID = model.WarehouseID,
                CurrencyID = model.CurrencyID,
                TermsID = model.TermsID,
                TermsStart = model.TermsStart,
                GLPurchaseAccount = model.GLPurchaseAccount,
                TaxIDNo = model.TaxIDNo,
                VATTaxIDNumber = model.VATTaxIDNumber,
                VatTaxOtherNumber = model.VatTaxOtherNumber,
                TaxGroupID = model.TaxGroupID,
                CreditLimit = model.CreditLimit,
                AvailibleCredit = model.AvailibleCredit,
                CreditComments = model.CreditComments,
                CreditRating = model.CreditRating,
                ApprovalDate = model.ApprovalDate,
                CustomerSince = model.CustomerSince,
                FreightPayment = model.FreightPayment,
                CustomerSpecialInstructions = model.CustomerSpecialInstructions,
                SpecialTerms = model.SpecialTerms,
                ConvertedFromCustomer = model.ConvertedFromCustomer,
                VendorRegionID = model.VendorRegionID,
                VendorSourceID = model.VendorSourceID,
                VendorIndustryID = model.VendorIndustryID,
                Comfirmed = model.Comfirmed,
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

        public async Task DeleteVendorInfo(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _vendorInfoRepo.DeleteAsync(_vendorInfoRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<VendorInformation>> GetAllVendorInfo(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {

                var vendorInfo =
                    from model in _vendorInfoRepo.GetAll()
                    join vendorType in _vendorTypesRepo.GetAll() on model.VendorTypeID equals vendorType.Id
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.VendorName.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new VendorInformation
                    {
                        Id = model.Id,
                        VendorName = model.VendorName,
                        AccountStatus = model.AccountStatus,
                        VendorAddress1 = model.VendorAddress1,
                        VendorAddress2 = model.VendorAddress2,
                        VendorAddress3 = model.VendorAddress3,
                        VendorCity = model.VendorCity,
                        VendorState = model.VendorState,
                        VendorZip = model.VendorZip,
                        VendorCountry = model.VendorCountry,
                        VendorPhone = model.VendorPhone,
                        VendorFax = model.VendorFax,
                        VendorWebPage = model.VendorWebPage,
                        VendorTypeID = model.VendorTypeID,
                        AccountNumber = model.AccountNumber,
                        ContactID = model.ContactID,
                        WarehouseID = model.WarehouseID,
                        CurrencyID = model.CurrencyID,
                        TermsID = model.TermsID,
                        TermsStart = model.TermsStart,
                        GLPurchaseAccount = model.GLPurchaseAccount,
                        TaxIDNo = model.TaxIDNo,
                        VATTaxIDNumber = model.VATTaxIDNumber,
                        VatTaxOtherNumber = model.VatTaxOtherNumber,
                        TaxGroupID = model.TaxGroupID,
                        CreditLimit = model.CreditLimit,
                        AvailibleCredit = model.AvailibleCredit,
                        CreditComments = model.CreditComments,
                        CreditRating = model.CreditRating,
                        ApprovalDate = model.ApprovalDate,
                        CustomerSince = model.CustomerSince,
                        FreightPayment = model.FreightPayment,
                        CustomerSpecialInstructions = model.CustomerSpecialInstructions,
                        SpecialTerms = model.SpecialTerms,
                        ConvertedFromCustomer = model.ConvertedFromCustomer,
                        VendorRegionID = model.VendorRegionID,
                        VendorSourceID = model.VendorSourceID,
                        VendorIndustryID = model.VendorIndustryID,
                        Comfirmed = model.Comfirmed,
                        ReferedBy = model.ReferedBy,
                        ReferedDate = model.ReferedDate,
                        ReferalURL = model.ReferalURL,
                        AccountBalance = model.AccountBalance,
                        VendorTypeName = vendorType.Name,
                        Note = model.Note
                    };

                return await vendorInfo.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<VendorInformation> GetVendorInfo(int Id)
        {
            var model = _vendorInfoRepo.FirstOrDefault(x => x.Id == Id);

            var vendorType = _vendorTypesRepo.FirstOrDefault(x => x.Id == model.VendorTypeID);


            return new VendorInformation
            {
                Id = model.Id,
                VendorName = model.VendorName,
                AccountStatus = model.AccountStatus,
                VendorAddress1 = model.VendorAddress1,
                VendorAddress2 = model.VendorAddress2,
                VendorAddress3 = model.VendorAddress3,
                VendorCity = model.VendorCity,
                VendorState = model.VendorState,
                VendorZip = model.VendorZip,
                VendorCountry = model.VendorCountry,
                VendorPhone = model.VendorPhone,
                VendorFax = model.VendorFax,
                VendorWebPage = model.VendorWebPage,
                VendorTypeID = model.VendorTypeID,
                AccountNumber = model.AccountNumber,
                ContactID = model.ContactID,
                WarehouseID = model.WarehouseID,
                CurrencyID = model.CurrencyID,
                TermsID = model.TermsID,
                TermsStart = model.TermsStart,
                GLPurchaseAccount = model.GLPurchaseAccount,
                TaxIDNo = model.TaxIDNo,
                VATTaxIDNumber = model.VATTaxIDNumber,
                VatTaxOtherNumber = model.VatTaxOtherNumber,
                TaxGroupID = model.TaxGroupID,
                CreditLimit = model.CreditLimit,
                AvailibleCredit = model.AvailibleCredit,
                CreditComments = model.CreditComments,
                CreditRating = model.CreditRating,
                ApprovalDate = model.ApprovalDate,
                CustomerSince = model.CustomerSince,
                FreightPayment = model.FreightPayment,
                CustomerSpecialInstructions = model.CustomerSpecialInstructions,
                SpecialTerms = model.SpecialTerms,
                ConvertedFromCustomer = model.ConvertedFromCustomer,
                VendorRegionID = model.VendorRegionID,
                VendorSourceID = model.VendorSourceID,
                VendorIndustryID = model.VendorIndustryID,
                Comfirmed = model.Comfirmed,
                ReferedBy = model.ReferedBy,
                ReferedDate = model.ReferedDate,
                ReferalURL = model.ReferalURL,
                AccountBalance = model.AccountBalance,
                VendorTypeName = vendorType.Name,
                Note = model.Note
            };
        }

        public async Task<bool> UpdateVendorInfo(VendorInformation model, int Id)
        {
            var vendorInfo = _vendorInfoRepo.FirstOrDefault(x => x.Id == Id);

            

            vendorInfo.VendorName = model.VendorName;
            vendorInfo.AccountStatus = model.AccountStatus;
            vendorInfo.VendorAddress1 = model.VendorAddress1;
            vendorInfo.VendorAddress2 = model.VendorAddress2;
            vendorInfo.VendorAddress3 = model.VendorAddress3;
            vendorInfo.VendorCity = model.VendorCity;
            vendorInfo.VendorState = model.VendorState;
            vendorInfo.VendorZip = model.VendorZip;
            vendorInfo.VendorCountry = model.VendorCountry;
            vendorInfo.VendorPhone = model.VendorPhone;
            vendorInfo.VendorFax = model.VendorFax;
            vendorInfo.VendorWebPage = model.VendorWebPage;
            vendorInfo.VendorTypeID = model.VendorTypeID;
            vendorInfo.AccountNumber = model.AccountNumber;
            vendorInfo.ContactID = model.ContactID;
            vendorInfo.WarehouseID = model.WarehouseID;
            vendorInfo.CurrencyID = model.CurrencyID;
            vendorInfo.TermsID = model.TermsID;
            vendorInfo.TermsStart = model.TermsStart;
            vendorInfo.GLPurchaseAccount = model.GLPurchaseAccount;
            vendorInfo.TaxIDNo = model.TaxIDNo;
            vendorInfo.VATTaxIDNumber = model.VATTaxIDNumber;
            vendorInfo.VatTaxOtherNumber = model.VatTaxOtherNumber;
            vendorInfo.TaxGroupID = model.TaxGroupID;
            vendorInfo.CreditLimit = model.CreditLimit;
            vendorInfo.AvailibleCredit = model.AvailibleCredit;
            vendorInfo.CreditComments = model.CreditComments;
            vendorInfo.CreditRating = model.CreditRating;
            vendorInfo.ApprovalDate = model.ApprovalDate;
            vendorInfo.CustomerSince = model.CustomerSince;
            vendorInfo.FreightPayment = model.FreightPayment;
            vendorInfo.CustomerSpecialInstructions = model.CustomerSpecialInstructions;
            vendorInfo.SpecialTerms = model.SpecialTerms;
            vendorInfo.ConvertedFromCustomer = model.ConvertedFromCustomer;
            vendorInfo.VendorRegionID = model.VendorRegionID;
            vendorInfo.VendorSourceID = model.VendorSourceID;
            vendorInfo.VendorIndustryID = model.VendorIndustryID;
            vendorInfo.Comfirmed = model.Comfirmed;
            vendorInfo.ReferedBy = model.ReferedBy;
            vendorInfo.ReferedDate = model.ReferedDate;
            vendorInfo.ReferalURL = model.ReferalURL;
            vendorInfo.AccountBalance = model.AccountBalance;
            vendorInfo.Note = model.Note;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

    }
}