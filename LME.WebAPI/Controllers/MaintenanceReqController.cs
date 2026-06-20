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
    public class MaintenanceReqController : BaseController
    {
        private readonly IMaintenanceReqService _maintenanceReqService;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public MaintenanceReqController(IMaintenanceReqService maintenanceReqService, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _maintenanceReqService = maintenanceReqService;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region Maintenance Requests
        [HttpPost]
        [Route("AddRequest")]
        public async Task<IServiceResponse<bool>> AddRequest(MaintenanceRequest model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _maintenanceReqService.AddRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllRequests")]
        [Route("GetAllRequests/{pageNumber}/{pageSize}")]
        [Route("GetAllRequests/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<MaintenanceRequest>>> GetAllRequests(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var MaintenanceRequest = await _maintenanceReqService.GetAllRequest(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<MaintenanceRequest>>
                {
                    Object = MaintenanceRequest
                };
            });
        }


        [HttpPost]
        [Route("GetAllRequest")]
        [Route("GetAllRequest/{pageNumber}/{pageSize}")]
        [Route("GetAllRequest/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<MaintenanceRequest>>> GetAllRequests(DateModel search, int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var MaintenanceRequest = await _maintenanceReqService.GetAllRequest(search, pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<MaintenanceRequest>>
                {
                    Object = MaintenanceRequest
                };
            });
        }


        [HttpGet]
        [Route("GetCancelledRequests")]
        [Route("GetCancelledRequests/{pageNumber}/{pageSize}")]
        [Route("GetCancelledRequests/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<MaintenanceRequest>>> GetCancelledRequests(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var MaintenanceRequest = await _maintenanceReqService.GetCancelledRequest(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<MaintenanceRequest>>
                {
                    Object = MaintenanceRequest
                };
            });
        }

        [HttpGet]
        [Route("GetRequest/{id}")]
        public async Task<IServiceResponse<MaintenanceRequest>> GetRequest(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var MaintenanceRequest = await _maintenanceReqService.GetRequest(id);

                return new ServiceResponse<MaintenanceRequest>
                {
                    Object = MaintenanceRequest
                };
            });
        }

        [HttpPut]
        [Route("UpdateRequest/{id}")]
        public async Task<IServiceResponse<bool>> UpdateRequest(MaintenanceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _maintenanceReqService.UpdateRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("VerifyRequest/{id}")]
        public async Task<IServiceResponse<bool>> VerifyRequest(MaintenanceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _maintenanceReqService.VerifyRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("ApproveRequest/{id}")]
        public async Task<IServiceResponse<bool>> ApproveRequest(MaintenanceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _maintenanceReqService.ApproveRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("IssueRequest/{id}")]
        public async Task<IServiceResponse<bool>> IssueRequest(MaintenanceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _maintenanceReqService.IssueRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("CancelRequest/{id}")]
        public async Task<IServiceResponse<bool>> CancelRequest(MaintenanceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _maintenanceReqService.CancelRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("PayRequest/{id}")]
        public async Task<IServiceResponse<bool>> PayRequest(MaintenanceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _maintenanceReqService.PayRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteRequest/{id}")]
        public async Task<IServiceResponse<bool>> DeleteRequest(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _maintenanceReqService.DeleteRequest(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion
    }
}
