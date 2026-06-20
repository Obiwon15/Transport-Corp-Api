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
    public class InventoryRequestsController : BaseController
    {
        private readonly IInventoryRequestsService _InventoryRequestsService;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public InventoryRequestsController(IInventoryRequestsService InventoryRequestsService, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _InventoryRequestsService = InventoryRequestsService;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region Inventory Requests
        [HttpPost]
        [Route("AddRequest")]
        public async Task<IServiceResponse<bool>> AddRequest(InventoryRequests model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.AddRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllRequests")]
        [Route("GetAllRequests/{pageNumber}/{pageSize}")]
        [Route("GetAllRequests/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<InventoryRequests>>> GetAllRequests(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var InventoryRequests = await _InventoryRequestsService.GetAllRequests(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<InventoryRequests>>
                {
                    Object = InventoryRequests
                };
            });
        }

        [HttpPost]
        [Route("GetAllRequest")]
        [Route("GetAllRequest/{pageNumber}/{pageSize}")]
        [Route("GetAllRequest/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<InventoryRequests>>> GetAllRequests(DateModel search, int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var InventoryRequests = await _InventoryRequestsService.GetAllRequests(search, pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<InventoryRequests>>
                {
                    Object = InventoryRequests
                };
            });
        }

        [HttpGet]
        [Route("GetAllDebits")]
        [Route("GetAllDebits/{pageNumber}/{pageSize}")]
        [Route("GetAllDebits/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<InventoryRequests>>> GetAllDebits(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var InventoryRequests = await _InventoryRequestsService.GetAllDebits(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<InventoryRequests>>
                {
                    Object = InventoryRequests
                };
            });
        }


        [HttpGet]
        [Route("GetCancelledRequests")]
        [Route("GetCancelledRequests/{pageNumber}/{pageSize}")]
        [Route("GetCancelledRequests/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<InventoryRequests>>> GetCancelledRequests(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var InventoryRequests = await _InventoryRequestsService.GetCancelledRequests(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<InventoryRequests>>
                {
                    Object = InventoryRequests
                };
            });
        }

        [HttpGet]
        [Route("GetRequest/{id}")]
        public async Task<IServiceResponse<InventoryRequests>> GetRequest(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var InventoryRequests = await _InventoryRequestsService.GetRequest(id);

                return new ServiceResponse<InventoryRequests>
                {
                    Object = InventoryRequests
                };
            });
        }

        [HttpPut]
        [Route("UpdateRequest/{id}")]
        public async Task<IServiceResponse<bool>> UpdateRequest(InventoryRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.UpdateRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("VerifyRequest/{id}")]
        public async Task<IServiceResponse<bool>> VerifyRequest(InventoryRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.VerifyRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("VerifyRequest")]
        public async Task<IServiceResponse<bool>> VerifyRequest(List<InventoryRequests> model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.VerifyRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("VerifyRequest")]
        public async Task<IServiceResponse<bool>> VerifyRequest(List<int> model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.VerifyRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("ApproveRequest")]
        public async Task<IServiceResponse<bool>> ApproveRequest(List<int> model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.ApproveRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }


        [HttpPut]
        [Route("IssueRequest")]
        public async Task<IServiceResponse<bool>> IssueRequest(List<int> model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.IssueRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("ApproveRequest/{id}")]
        public async Task<IServiceResponse<bool>> ApproveRequest(InventoryRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.ApproveRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("IssueRequest/{id}")]
        public async Task<IServiceResponse<bool>> IssueRequest(InventoryRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.IssueRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("DebitCaptured/{id}")]
        public async Task<IServiceResponse<bool>> DebitCaptured(InventoryRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.DebitCaptured(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("CancelRequest/{id}")]
        public async Task<IServiceResponse<bool>> CancelRequest(InventoryRequests model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.CancelRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteRequest/{id}")]
        public async Task<IServiceResponse<bool>> DeleteRequest(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _InventoryRequestsService.DeleteRequest(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}