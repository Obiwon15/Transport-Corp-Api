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
    public class VendorInfoController : BaseController
    {
        private readonly IVendorInformationService _vendorInfoService;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public VendorInfoController(IVendorInformationService vendorInfoService, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _vendorInfoService = vendorInfoService;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region vendor information
        [HttpPost]
        [Route("AddVendorInfo")]
        public async Task<IServiceResponse<bool>> AddVendorInfo(VendorInformation model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _vendorInfoService.AddVendorInfo(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllVendorInfos")]
        [Route("GetAllVendorInfos/{pageNumber}/{pageSize}")]
        [Route("GetAllVendorInfos/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<VendorInformation>>> GetAllVendorInfos(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var vendorInfo = await _vendorInfoService.GetAllVendorInfo(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<VendorInformation>>
                {
                    Object = vendorInfo
                };
            });
        }

        [HttpGet]
        [Route("GetVendorInfo/{id}")]
        public async Task<IServiceResponse<VendorInformation>> GetVendorInfo(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var vendorInfo = await _vendorInfoService.GetVendorInfo(id);

                return new ServiceResponse<VendorInformation>
                {
                    Object = vendorInfo
                };
            });
        }

        [HttpPut]
        [Route("UpdateVendorInfo/{id}")]
        public async Task<IServiceResponse<bool>> UpdateVendorInfo(VendorInformation model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _vendorInfoService.UpdateVendorInfo(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteVendorInfo/{id}")]
        public async Task<IServiceResponse<bool>> DeleteVendorInfo(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _vendorInfoService.DeleteVendorInfo(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}