using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LME.WebAPI.Controllers
{
    [Authorize]
    public class VendorController : BaseController
    {
        private readonly IVendorService _vendorService;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public VendorController(IVendorService vendorService, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _vendorService = vendorService;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        [Route("Get/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<VendorDTO>>> GetAllVendors(int pageNumber = 1,
            int pageSize = WebConstants.DefaultPageSize, string query = null)
        {
            return await HandleApiOperationAsync(async () => {
                var vendors = await _vendorService.GetAllVendors(pageNumber, pageSize);

                return new ServiceResponse<IPagedList<VendorDTO>>
                {
                    Object = vendors
                };
            });
        }

        [HttpGet]
        [Route("GetVendor/{id}")]
        public async Task<IServiceResponse<VendorDTO>> GetVendor(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var vendor = await _vendorService.GetVendor(id);

                return new ServiceResponse<VendorDTO>
                {
                    Object = vendor
                };
            });
        }

        [HttpPost]
        [Route("AddVendor")]
        public async Task<IServiceResponse<bool>> AddVendor(VendorDTO vendor)
        {
            return await HandleApiOperationAsync(async () => {
                await _vendorService.AddVendor(vendor);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("UpdateVendor/{id}")]
        public async Task<IServiceResponse<bool>> UpdateVendor(int id, VendorDTO vendor)
        {
            return await HandleApiOperationAsync(async () => {
                await _vendorService.UpdateVendor(vendor, id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteVendor/{id}")]
        public async Task<IServiceResponse<bool>> DeleteVendor(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _vendorService.DeleteVendor(id);

                return new ServiceResponse<bool>(true);
            });
        }
    }
}