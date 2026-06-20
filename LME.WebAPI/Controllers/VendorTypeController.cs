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
    public class VendorTypeController : BaseController
    {
        private readonly IVendorTypesService _vendorTypes;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public VendorTypeController(IVendorTypesService vendorTypes, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _vendorTypes = vendorTypes;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region vendor type
        [HttpPost]
        [Route("AddVendorType")]
        public async Task<IServiceResponse<bool>> AddVendorType(VendorTypes model)
        {
            return await HandleApiOperationAsync(async () => {
                await _vendorTypes.AddVendorTypes(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllVendorTypes")]
        [Route("GetAllVendorTypes/{pageNumber}/{pageSize}")]
        [Route("GetAllVendorTypes/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<VendorTypes>>> GetAllVendorTypes(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () => {

                var vendorType = await _vendorTypes.GetAllVendorTypes(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<VendorTypes>>
                {
                    Object = vendorType
                };
            });
        }

        [HttpGet]
        [Route("GetVendorType/{id}")]
        public async Task<IServiceResponse<VendorTypes>> GetVendorType(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var vendorType = await _vendorTypes.GetVendorType(id);

                return new ServiceResponse<VendorTypes>
                {
                    Object = vendorType
                };
            });
        }

        [HttpPut]
        [Route("UpdateVendorType/{id}")]
        public async Task<IServiceResponse<bool>> UpdateVendorType(VendorTypes model, int Id)
        {
            return await HandleApiOperationAsync(async () => {
                await _vendorTypes.UpdateVendorType(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteVendorType/{id}")]
        public async Task<IServiceResponse<bool>> DeleteVendorType(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _vendorTypes.DeleteVendorType(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


        #region brand type
        [HttpPost]
        [Route("AddBrandType")]
        public async Task<IServiceResponse<bool>> AddBrandType(BrandType model)
        {
            return await HandleApiOperationAsync(async () => {
                await _vendorTypes.AddBrandType(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllBrandType")]
        [Route("GetAllBrandType/{pageNumber}/{pageSize}")]
        [Route("GetAllBrandType/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<BrandType>>> GetAllBrandType(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () => {

                var brandType = await _vendorTypes.GetAllBrandType(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<BrandType>>
                {
                    Object = brandType
                };
            });
        }

        [HttpGet]
        [Route("GetBrandType/{id}")]
        public async Task<IServiceResponse<BrandType>> GetBrandType(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var vendorType = await _vendorTypes.GetBrandType(id);

                return new ServiceResponse<BrandType>
                {
                    Object = vendorType
                };
            });
        }

        [HttpPut]
        [Route("UpdateBrandType/{id}")]
        public async Task<IServiceResponse<bool>> UpdateBrandType(BrandType model, int Id)
        {
            return await HandleApiOperationAsync(async () => {
                await _vendorTypes.UpdateBrandType(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteBrandType/{id}")]
        public async Task<IServiceResponse<bool>> DeleteBrandType(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _vendorTypes.DeleteBrandType(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}