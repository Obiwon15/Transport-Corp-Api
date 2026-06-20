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
    public interface ICustomerTypesService
    {
       
        #region Customer Types
        Task AddCustomerTypes(CustomerTypes model);
        Task<CustomerTypes> GetCustomerType(int Id);
        Task<IPagedList<CustomerTypes>> GetAllCustomerTypes(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateCustomerType(CustomerTypes model, int Id);
        Task DeleteCustomerType(int Id);
        #endregion

      
    }
    public class CustomerTypesService : ICustomerTypesService
    {

        
        private readonly IRepository<CustomerTypes> _CustomerTypesRepo;
        
        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        
        private readonly IUserService _userSvc;
        public CustomerTypesService(
          
             IRepository<CustomerTypes> CustomerTypesRepo,
            
            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            
            IUserService userSvc
            )
        {
            
            _CustomerTypesRepo = CustomerTypesRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;
        }

        
        public async Task AddCustomerTypes(CustomerTypes model)
        {
            model.CustomerTypeDescription = model.CustomerTypeDescription.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);



            _CustomerTypesRepo.Insert(new CustomerTypes
            {
                CustomerTypeDescription = model.CustomerTypeDescription,
                SalesControlAccount = model.SalesControlAccount,
                COSControlAccount = model.COSControlAccount,
                DebtorsControlAccount = model.DebtorsControlAccount,
                CurrencyExchangeGainOrLossAccount = model.CurrencyExchangeGainOrLossAccount,
                DiscountsAccount = model.DiscountsAccount,
                BillingType = model.BillingType,
                DiscountRate = model.DiscountRate,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId
            });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteCustomerType(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _CustomerTypesRepo.DeleteAsync(_CustomerTypesRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<CustomerTypes>> GetAllCustomerTypes(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {
                var CustomerType =
                    from model in _CustomerTypesRepo.GetAll()
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.CustomerTypeDescription.Contains(searchTerm)// ||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new CustomerTypes
                    {
                        Id = model.Id,
                        CustomerTypeDescription = model.CustomerTypeDescription,
                        SalesControlAccount = model.SalesControlAccount,
                        COSControlAccount = model.COSControlAccount,
                        DebtorsControlAccount = model.DebtorsControlAccount,
                        CurrencyExchangeGainOrLossAccount = model.CurrencyExchangeGainOrLossAccount,
                        DiscountsAccount = model.DiscountsAccount,
                        BillingType = model.BillingType,
                        DiscountRate = model.DiscountRate,
                    };

                return await CustomerType.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

       
        public async Task<CustomerTypes> GetCustomerType(int Id)
        {
            var model = _CustomerTypesRepo.FirstOrDefault(x => x.Id == Id);

            return new CustomerTypes
            {
                Id = model.Id,
                CustomerTypeDescription = model.CustomerTypeDescription,
                SalesControlAccount = model.SalesControlAccount,
                COSControlAccount = model.COSControlAccount,
                DebtorsControlAccount = model.DebtorsControlAccount,
                CurrencyExchangeGainOrLossAccount = model.CurrencyExchangeGainOrLossAccount,
                DiscountsAccount = model.DiscountsAccount,
                BillingType = model.BillingType,
                DiscountRate = model.DiscountRate,
            };
        }


        public async Task<bool> UpdateCustomerType(CustomerTypes model, int Id)
        {
            var CustomerType = _CustomerTypesRepo.FirstOrDefault(x => x.Id == Id);

            //CustomerType.Id = model.Id;
            CustomerType.CustomerTypeDescription = model.CustomerTypeDescription;
            CustomerType.SalesControlAccount = model.SalesControlAccount;
            CustomerType.COSControlAccount = model.COSControlAccount;
            CustomerType.DebtorsControlAccount = model.DebtorsControlAccount;
            CustomerType.CurrencyExchangeGainOrLossAccount = model.CurrencyExchangeGainOrLossAccount;
            CustomerType.DiscountsAccount = model.DiscountsAccount;
            CustomerType.BillingType = model.BillingType;
            CustomerType.DiscountRate = model.DiscountRate;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
   
    }
}