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
    public class ServiceRequestController : BaseController
    {
        private readonly IServiceRequestService _ServiceRequestService;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public ServiceRequestController(IServiceRequestService ServiceRequestService, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _ServiceRequestService = ServiceRequestService;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region Service Requests
        [HttpPost]
        [Route("AddRequest")]
        public async Task<IServiceResponse<bool>> AddRequest(ServiceRequest model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.AddRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllRequests")]
        [Route("GetAllRequests/{pageNumber}/{pageSize}")]
        [Route("GetAllRequests/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<ServiceRequest>>> GetAllRequests(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var ServiceRequest = await _ServiceRequestService.GetAllRequest(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<ServiceRequest>>
                {
                    Object = ServiceRequest
                };
            });
        }

        [HttpPost]
        [Route("GetAllRequest")]
        [Route("GetAllRequest/{pageNumber}/{pageSize}")]
        [Route("GetAllRequest/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<ServiceRequest>>> GetAllRequests(DateModel search,  int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var ServiceRequest = await _ServiceRequestService.GetAllRequest(search, pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<ServiceRequest>>
                {
                    Object = ServiceRequest
                };
            });
        }


        [HttpGet]
        [Route("GetCancelledRequests")]
        [Route("GetCancelledRequests/{pageNumber}/{pageSize}")]
        [Route("GetCancelledRequests/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<ServiceRequest>>> GetCancelledRequests(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var ServiceRequest = await _ServiceRequestService.GetCancelledRequest(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<ServiceRequest>>
                {
                    Object = ServiceRequest
                };
            });
        }

        [HttpGet]
        [Route("GetRequest/{id}")]
        public async Task<IServiceResponse<ServiceRequest>> GetRequest(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var ServiceRequest = await _ServiceRequestService.GetRequest(id);

                return new ServiceResponse<ServiceRequest>
                {
                    Object = ServiceRequest
                };
            });
        }

        [HttpPut]
        [Route("UpdateRequest/{id}")]
        public async Task<IServiceResponse<bool>> UpdateRequest(ServiceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.UpdateRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("VerifyRequest")]
        public async Task<IServiceResponse<bool>> VerifyRequest([FromBody]List<int> model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.VerifyRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("ApproveRequest")]
        public async Task<IServiceResponse<bool>> ApproveRequest(List<int> model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.ApproveRequest(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("VerifyRequest/{id}")]
        public async Task<IServiceResponse<bool>> VerifyRequest(ServiceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.VerifyRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("ApproveRequest/{id}")]
        public async Task<IServiceResponse<bool>> ApproveRequest(ServiceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.ApproveRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("IssueRequest/{id}")]
        public async Task<IServiceResponse<bool>> IssueRequest(ServiceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.IssueRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("PayRequest/{id}")]
        public async Task<IServiceResponse<bool>> PayRequest(ServiceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.PayRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("CancelRequest/{id}")]
        public async Task<IServiceResponse<bool>> CancelRequest(ServiceRequest model, int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.CancelRequest(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteRequest/{id}")]
        public async Task<IServiceResponse<bool>> DeleteRequest(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _ServiceRequestService.DeleteRequest(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}