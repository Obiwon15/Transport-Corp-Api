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
    public interface IAccountStatusesService
    {
        #region Account Statuses
        Task AddAccountStat(AccountStatuses model);
        Task<AccountStatuses> GetAccountStat(int Id);
        Task<IPagedList<AccountStatuses>> GetAllAccountStat(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateAccountStat(AccountStatuses model, int Id);
        Task DeleteAccountStat(int Id);
        #endregion

    }
    public class AccountStatusesService : IAccountStatusesService
    {

        private readonly IRepository<AccountStatuses> _accountStatRepo;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userSvc;


        public AccountStatusesService(
             IRepository<AccountStatuses> accountStatRepo,
            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            IUserService userSvc
            )
        {
            _accountStatRepo = accountStatRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;

        }

        public async Task AddAccountStat(AccountStatuses model)
        {
            model.AccountStatus = model.AccountStatus.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);


            _accountStatRepo.Insert(new AccountStatuses
            {

                AccountStatus = model.AccountStatus,
                AccountStatusDescription = model.AccountStatusDescription,
                UserType = model.UserType,

                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId
            });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAccountStat(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _accountStatRepo.DeleteAsync(_accountStatRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<AccountStatuses>> GetAllAccountStat(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {
                var vendorInfo =
                    from model in _accountStatRepo.GetAll()
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.AccountStatus.Contains(searchTerm) //||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new AccountStatuses
                    {
                        Id = model.Id,
                        AccountStatus = model.AccountStatus,
                        AccountStatusDescription = model.AccountStatusDescription,
                        UserType = model.UserType,

                    };

                return await vendorInfo.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<AccountStatuses> GetAccountStat(int Id)
        {
            var model = _accountStatRepo.FirstOrDefault(x => x.Id == Id);

            return new AccountStatuses
            {
                Id = model.Id,
                AccountStatus = model.AccountStatus,
                AccountStatusDescription = model.AccountStatusDescription,
                UserType = model.UserType,

            };
        }

        public async Task<bool> UpdateAccountStat(AccountStatuses model, int Id)
        {
            var accountStat = _accountStatRepo.FirstOrDefault(x => x.Id == Id);

            accountStat.AccountStatus = model.AccountStatus;
            accountStat.AccountStatusDescription = model.AccountStatusDescription;
            accountStat.UserType = model.UserType;


            await _unitOfWork.SaveChangesAsync();

            return true;
        }

    }
}