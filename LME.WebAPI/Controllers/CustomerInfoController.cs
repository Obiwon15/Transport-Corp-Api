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
    public class CustomerInfoController : BaseController
    {
        private readonly ICustomerInformationService _CustomerInfoService;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public CustomerInfoController(ICustomerInformationService CustomerInfoService, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _CustomerInfoService = CustomerInfoService;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region Customer information
        [HttpPost]
        [Route("AddCustomerInfo")]
        public async Task<IServiceResponse<bool>> AddCustomerInfo(CustomerInformation model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _CustomerInfoService.AddCustomerInfo(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllCustomerInfos")]
        [Route("GetAllCustomerInfos/{pageNumber}/{pageSize}")]
        [Route("GetAllCustomerInfos/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<CustomerInformation>>> GetAllCustomerInfos(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var CustomerInfo = await _CustomerInfoService.GetAllCustomerInfo(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<CustomerInformation>>
                {
                    Object = CustomerInfo
                };
            });
        }

        [HttpGet]
        [Route("GetCustomerInfo/{id}")]
        public async Task<IServiceResponse<CustomerInformation>> GetCustomerInfo(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var CustomerInfo = await _CustomerInfoService.GetCustomerInfo(id);

                return new ServiceResponse<CustomerInformation>
                {
                    Object = CustomerInfo
                };
            });
        }

        [HttpPut]
        [Route("UpdateCustomerInfo/{id}")]
        public async Task<IServiceResponse<bool>> UpdateCustomerInfo(CustomerInformation model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _CustomerInfoService.UpdateCustomerInfo(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteCustomerInfo/{id}")]
        public async Task<IServiceResponse<bool>> DeleteCustomerInfo(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _CustomerInfoService.DeleteCustomerInfo(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}