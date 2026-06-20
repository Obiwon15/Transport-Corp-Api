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
    public class CustomerTypeController : BaseController
    {
        private readonly ICustomerTypesService _CustomerTypes;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public CustomerTypeController(ICustomerTypesService CustomerTypes, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _CustomerTypes = CustomerTypes;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region Customer Types
        [HttpPost]
        [Route("AddCustomerType")]
        public async Task<IServiceResponse<bool>> AddCustomerType(CustomerTypes model)
        {
            return await HandleApiOperationAsync(async () => {
                await _CustomerTypes.AddCustomerTypes(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllCustomerTypes")]
        [Route("GetAllCustomerTypes/{pageNumber}/{pageSize}")]
        [Route("GetAllCustomerTypes/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<CustomerTypes>>> GetAllCustomerTypes(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () => {

                var CustomerType = await _CustomerTypes.GetAllCustomerTypes(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<CustomerTypes>>
                {
                    Object = CustomerType
                };
            });
        }

        [HttpGet]
        [Route("GetCustomerType/{id}")]
        public async Task<IServiceResponse<CustomerTypes>> GetCustomerType(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var CustomerType = await _CustomerTypes.GetCustomerType(id);

                return new ServiceResponse<CustomerTypes>
                {
                    Object = CustomerType
                };
            });
        }

        [HttpPut]
        [Route("UpdateCustomerType/{id}")]
        public async Task<IServiceResponse<bool>> UpdateCustomerType(CustomerTypes model, int Id)
        {
            return await HandleApiOperationAsync(async () => {
                await _CustomerTypes.UpdateCustomerType(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteCustomerType/{id}")]
        public async Task<IServiceResponse<bool>> DeleteCustomerType(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _CustomerTypes.DeleteCustomerType(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}