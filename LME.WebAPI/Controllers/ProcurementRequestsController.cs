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
    public class ProcurementRequestsController : BaseController
    {
        private readonly IProcurementRequestsService _ProcurementRequestsService;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public ProcurementRequestsController(IProcurementRequestsService ProcurementRequestsService, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _ProcurementRequestsService = ProcurementRequestsService;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region Procurement Requests
        [HttpPost]
        [Route("AddRequest")]
        public async Task<IServiceResponse<bool>> AddRequest(ProcurementRequests model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ProcurementRequestsService.AddRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllRequests")]
        [Route("GetAllRequests/{pageNumber}/{pageSize}")]
        [Route("GetAllRequests/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<ProcurementRequests>>> GetAllRequests(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var ProcurementRequests = await _ProcurementRequestsService.GetAllRequests(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<ProcurementRequests>>
                {
                    Object = ProcurementRequests
                };
            });
        }

        [HttpPost]
        [Route("GetAllRequest")]
        [Route("GetAllRequest/{pageNumber}/{pageSize}")]
        [Route("GetAllRequest/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<ProcurementRequests>>> GetAllRequests(DateModel search, int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var ProcurementRequests = await _ProcurementRequestsService.GetAllRequests(search, pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<ProcurementRequests>>
                {
                    Object = ProcurementRequests
                };
            });
        }


        [HttpGet]
        [Route("GetCancelledRequests")]
        [Route("GetCancelledRequests/{pageNumber}/{pageSize}")]
        [Route("GetCancelledRequests/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<ProcurementRequests>>> GetCancelledRequests(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var ProcurementRequests = await _ProcurementRequestsService.GetCancelledRequests(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<ProcurementRequests>>
                {
                    Object = ProcurementRequests
                };
            });
        }

        [HttpGet]
        [Route("GetRequest/{id}")]
        public async Task<IServiceResponse<ProcurementRequests>> GetRequest(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var ProcurementRequests = await _ProcurementRequestsService.GetRequest(id);

                return new ServiceResponse<ProcurementRequests>
                {
                    Object = ProcurementRequests
                };
            });
        }

        [HttpPut]
        [Route("UpdateRequest/{id}")]
        public async Task<IServiceResponse<bool>> UpdateRequest(ProcurementRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ProcurementRequestsService.UpdateRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("VerifyRequest/{id}")]
        public async Task<IServiceResponse<bool>> VerifyRequest(ProcurementRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ProcurementRequestsService.VerifyRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("ApproveRequest/{id}")]
        public async Task<IServiceResponse<bool>> ApproveRequest(ProcurementRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ProcurementRequestsService.ApproveRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("IssueRequest/{id}")]
        public async Task<IServiceResponse<bool>> IssueRequest(ProcurementRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ProcurementRequestsService.IssueRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("CancelRequest/{id}")]
        public async Task<IServiceResponse<bool>> CancelRequest(ProcurementRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ProcurementRequestsService.CancelRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteRequest/{id}")]
        public async Task<IServiceResponse<bool>> DeleteRequest(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ProcurementRequestsService.DeleteRequest(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}