using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LME.WebAPI.Controllers
{
    [Authorize]
    public class AppMenuController : BaseController
    {
        private readonly IInventorySetupService _inventorySetupService;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;
        private readonly IAppMenu _appMenuService;


        public AppMenuController(IInventorySetupService inventorySetupService, IServiceHelper serviceHelper, IUserService userManagerSvc,
            IAppMenu appMenuService)
        {
            _inventorySetupService = inventorySetupService;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
            _appMenuService = appMenuService;
        }

        #region AppMenuItem
       
        [HttpPost]
        [Route("AddAppMenuItem")]
        public async Task<IServiceResponse<bool>> AddAppMenuItem(AppMenuItemDTO model)
        {
            return await HandleApiOperationAsync(async () => {
                await _appMenuService.AddAppMenuItem(model);

                return new ServiceResponse<bool>(true);
            });
        }


        [HttpGet]
        [Route("GetAllMenuItems")]
        [Route("GetAllMenuItems/{pageNumber}/{pageSize}")]
        [Route("GetAllMenuItems/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<AppMenuItemDTO>>> GetAllNextNumbers(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () => {

                var menuItem = await _appMenuService.GetAllMenuItems(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<AppMenuItemDTO>>
                {
                    Object = menuItem
                };
            });
        }



        [HttpGet]
        [Route("GetMenuItem/{id}")]
        public async Task<IServiceResponse<AppMenuItemDTO>> GetMenuItem(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var menuItem = await _appMenuService.GetMenuItem(id);

                return new ServiceResponse<AppMenuItemDTO>
                {
                    Object = menuItem
                };
            });
        }

        [HttpPut]
        [Route("UpdateMenuItem/{id}")]
        public async Task<IServiceResponse<bool>> UpdateMenuItem(AppMenuItemDTO model, int Id)
        {
            return await HandleApiOperationAsync(async () => {
                await _appMenuService.UpdateMenuItem(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteMenuItem/{id}")]
        public async Task<IServiceResponse<bool>> DeleteMenuItem(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _appMenuService.DeleteMenuItem(id);

                return new ServiceResponse<bool>(true);
            });
        }
        #endregion

        #region AppMenuItemAccess

        [HttpPost]
        [Route("AddAppMenuItemAccess")]
        public async Task<IServiceResponse<bool>> AddAppMenuItemAccess(AppMenuItemAccessDTO model)
        {
            return await HandleApiOperationAsync(async () => {
                await _appMenuService.AddAppMenuItemAccess(model);

                return new ServiceResponse<bool>(true);
            });
        }


        [HttpGet]
        [Route("GetAllMenuItemsAccess")]
        [Route("GetAllMenuItemsAccess/{pageNumber}/{pageSize}")]
        [Route("GetAllMenuItemsAccess/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<AppMenuItemAccessDTO>>> GetAllMenuItemsAccess(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () => {

                var menuItem = await _appMenuService.GetAllMenuItemsAccess(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<AppMenuItemAccessDTO>>
                {
                    Object = menuItem
                };
            });
        }



        [HttpGet]
        [Route("GetMenuItemAccess/{id}")]
        public async Task<IServiceResponse<AppMenuItemAccessDTO>> GetMenuItemAccess(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var menuItem = await _appMenuService.GetMenuItemAccess(id);

                return new ServiceResponse<AppMenuItemAccessDTO>
                {
                    Object = menuItem
                };
            });
        }

        [HttpPut]
        [Route("UpdateMenuItemAccess/{id}")]
        public async Task<IServiceResponse<bool>> UpdateMenuItemAccess(AppMenuItemAccessDTO model, int Id)
        {
            return await HandleApiOperationAsync(async () => {
                await _appMenuService.UpdateMenuItemAccess(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteMenuItemAccess/{id}")]
        public async Task<IServiceResponse<bool>> DeleteMenuItemAccess(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _appMenuService.DeleteMenuItemAccess(id);

                return new ServiceResponse<bool>(true);
            });
        }
        #endregion
    }
}
