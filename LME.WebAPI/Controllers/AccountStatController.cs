using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LME.WebAPI.Controllers
{
    [Authorize]
    public class AccountStatController : BaseController
    {
        private readonly IAccountStatusesService _accountStat;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public AccountStatController(IAccountStatusesService accountStat, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _accountStat = accountStat;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region vendor information
        [HttpPost]
        [Route("AddAccountStat")]
        public async Task<IServiceResponse<bool>> AddAccountStat(AccountStatuses model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _accountStat.AddAccountStat(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllAccountStat")]
        [Route("GetAllAccountStat/{pageNumber}/{pageSize}")]
        [Route("GetAllAccountStat/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<AccountStatuses>>> GetAllAccountStat(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var vendorType = await _accountStat.GetAllAccountStat(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<AccountStatuses>>
                {
                    Object = vendorType
                };
            });
        }

        [HttpGet]
        [Route("GetAccountStat/{id}")]
        public async Task<IServiceResponse<AccountStatuses>> GetAccountStat(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var vendorType = await _accountStat.GetAccountStat(id);

                return new ServiceResponse<AccountStatuses>
                {
                    Object = vendorType
                };
            });
        }

        [HttpPut]
        [Route("UpdateAccountStat/{id}")]
        public async Task<IServiceResponse<bool>> UpdateAccountStat(AccountStatuses model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _accountStat.UpdateAccountStat(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteAccountStat/{id}")]
        public async Task<IServiceResponse<bool>> DeleteAccountStat(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _accountStat.DeleteAccountStat(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}