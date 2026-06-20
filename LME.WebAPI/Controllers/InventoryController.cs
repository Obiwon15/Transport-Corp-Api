using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LME.WebAPI.Controllers
{
    [Authorize]
    public class InventoryController : BaseController
    {
        private readonly IInventoryService _InventoryService;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public InventoryController(IInventoryService InventoryService, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _InventoryService = InventoryService;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region vendor info
        [HttpPost]
        [Route("AddInventory")]
        public async Task<IServiceResponse<bool>> AddInventory(Inventory model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryService.AddInventory(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllInventory")]
        [Route("GetAllInventory/{pageNumber}/{pageSize}")]
        [Route("GetAllInventory/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<Inventory>>> GetAllInventory(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var Inventory = await _InventoryService.GetAllInventory(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<Inventory>>
                {
                    Object = Inventory
                };
            });
        }


        [HttpGet]
        [Route("GetAllTracker")]
        [Route("GetAllTracker/{pageNumber}/{pageSize}")]
        [Route("GetAllTracker/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<InventoryTracker>>> GetAllTracker(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var inventoryTracker = await _InventoryService.GetAllTracker(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<InventoryTracker>>
                {
                    Object = inventoryTracker
                };
            });
        }


        [HttpGet]
        [Route("GetAllReport")]
        [Route("GetAllReport/{pageNumber}/{pageSize}")]
        [Route("GetAllReport/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<Inventory>>> GetAllReport(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var Inventory = await _InventoryService.GetAllReport(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<Inventory>>
                {
                    Object = Inventory
                };
            });
        }


        [HttpPost]
        [Route("GetAllReports")]
        [Route("GetAllReports/{pageNumber}/{pageSize}")]
        [Route("GetAllReports/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<Inventory>>> GetAllReport(DateModel search, int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var Inventory = await _InventoryService.GetAllReport(search, pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<Inventory>>
                {
                    Object = Inventory
                };
            });
        }

        [HttpGet]
        [Route("GetAllIssuedReport")]
        [Route("GetAllIssuedReport/{pageNumber}/{pageSize}")]
        [Route("GetAllIssuedReport/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<Inventory>>> GetAllIssuedReport(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var Inventory = await _InventoryService.GetAllIssuedReport(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<Inventory>>
                {
                    Object = Inventory
                };
            });
        }

        [HttpGet]
        [Route("GetInventory/{id}")]
        public async Task<IServiceResponse<Inventory>> GetInventory(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var Inventory = await _InventoryService.GetInventory(id);

                return new ServiceResponse<Inventory>
                {
                    Object = Inventory
                };
            });
        }

        [HttpPut]
        [Route("UpdateInventory/{id}")]
        public async Task<IServiceResponse<bool>> UpdateInventory(Inventory model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryService.UpdateInventory(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteInventory/{id}")]
        public async Task<IServiceResponse<bool>> DeleteInventory(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryService.DeleteInventory(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}