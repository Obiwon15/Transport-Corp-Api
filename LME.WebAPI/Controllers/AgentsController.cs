using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;

namespace LME.WebAPI.Controllers
{

    public class AgentsController : BaseController
    {
        //private readonly IUserService _userManagerSvc;
        private readonly IAgentsService _agntSvc;
        //private readonly IServiceHelper _serviceHelper;
        public AgentsController(IAgentsService agntSvc)
        {
            //_userManagerSvc = userManagerSvc;
            _agntSvc = agntSvc;
            //_serviceHelper = serviceHelper;
        }

        [HttpPost]
        [Route("Add")]
        public async Task<IServiceResponse<bool>> AddAgent(AgentDTO agent)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _agntSvc.AddAgent(agent);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("Update/{id}")]
        public async Task<IServiceResponse<bool>> UpdateAgent(int id, AgentDTO model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _agntSvc.UpdateAgent(id, model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        [Route("Get/{pageNumber}/{pageSize}/{search}")]
        public async Task<IServiceResponse<IPagedList<AgentDTO>>> GetAgents(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string search = null)
        {
            return await HandleApiOperationAsync(async () => {
                var agents = await _agntSvc.GetAgents(pageNumber, pageSize, search);

                return new ServiceResponse<IPagedList<AgentDTO>>
                {
                    Object = agents
                };
            });
        }

        [HttpGet]
        [Route("Get/{id}")]
        public async Task<IServiceResponse<AgentDTO>> GetEmployee(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var agent = await _agntSvc.GetAgent(id);

                return new ServiceResponse<AgentDTO>(agent);
            });
        }

        [HttpGet]
        [Route("GetAgentTransaction/{id}")]
        [Route("GetAgentTransaction/{id}/{pageNumber}/{pageSize}")]
        [Route("GetAgentTransaction/{id}/{pageNumber}/{pageSize}/{search}")]
        public async Task<IServiceResponse<IPagedList<AgentTransactionDTO>>> GetGetAgentTransactionAgents(int id, int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string search = null)
        {
            return await HandleApiOperationAsync(async () => {
                var agents = await _agntSvc.GetAgentTransaction(id, pageNumber, pageSize, search);

                return new ServiceResponse<IPagedList<AgentTransactionDTO>>
                {
                    Object = agents
                };
            });
        }

        [HttpGet]
        [Route("PayAgent/{id}/{amount}")]
        public async Task<IServiceResponse<decimal>> PayAgent(int id, decimal amount)
        {
            return await HandleApiOperationAsync(async () => {
                var agent = await _agntSvc.PayAgent(id, amount);

                return new ServiceResponse<decimal>(agent);
            });
        }

        [HttpGet]
        [Route("GetWalBal/{id}")]
        public async Task<IServiceResponse<decimal?>> GetWalBal(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var amount = await _agntSvc.GetWalBal(id);
                return new ServiceResponse<decimal?>(amount);
            });
        }
        [HttpPost]
        [Route("AddApplicant")]
        public async Task<IServiceResponse<bool>> AddApplicant(AgentDTO agent)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _agntSvc.AddApplicant(agent);

                return new ServiceResponse<bool>(true);
            });
        }
        [HttpGet]
        [Route("Approve/{Id}")]
        public async Task<IServiceResponse<bool>> ApproveApplicant(int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _agntSvc.ApproveApplicant(Id);

                return new ServiceResponse<bool>(true);
            });
        }
        [HttpGet]
        [Route("Deny/{Id}")]
        public async Task<IServiceResponse<bool>> DenyApplicant(int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _agntSvc.DenyApplicant(Id);

                return new ServiceResponse<bool>(true);
            });
        }
        [HttpGet]
        [Route("GetAgentApplicants")]
        [Route("GetAgentApplicants/{pageNumber}/{pageSize}")]
        [Route("GetAgentApplicants/{pageNumber}/{pageSize}/{search}")]
        public async Task<IServiceResponse<IPagedList<AgentDTO>>> GetAgentApplicants(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string search = null)
        {
            return await HandleApiOperationAsync(async () => {
                var agents = await _agntSvc.GetAgentApplicants(pageNumber, pageSize, search);

                return new ServiceResponse<IPagedList<AgentDTO>>
                {
                    Object = agents
                };
            });
        }
        [HttpPost]  
        [Route("AgentReports/{AgentId}")]
        [Route("AgentReports/{AgentId}/{pageNumber}/{pageSize}")]
        [Route("AgentReports/{AgentId}/{pageNumber}/{pageSize}/{search}")]
        public async Task<IServiceResponse<IPagedList<AgentDTO>>> AgentReports(int AgentId, DateModel date, int pageNumber, int pageSize, string search = null)
        {
            return await HandleApiOperationAsync(async () => {
                var agents = await _agntSvc.AgentReports(AgentId, date.StartDate, date.EndDate, pageNumber, pageSize, search);

                return new ServiceResponse<IPagedList<AgentDTO>>
                {
                    Object = agents
                };
            });
        }


        [HttpPost]
        [Route("PartnerReports/{AgentId}")]
        [Route("PartnerReports/{AgentId}/{pageNumber}/{pageSize}")]
        [Route("PartnerReports/{AgentId}/{pageNumber}/{pageSize}/{search}")]
        public async Task<IServiceResponse<IPagedList<SeatManagementDTO>>> GetTransactionsPaymentMethodReports(int AgentId, DateModel date, int pageNumber, int pageSize, string search = null)
        {
            return await HandleApiOperationAsync(async () => {
                var agents = await _agntSvc.GetTransactionsPaymentMethodReports(AgentId, date.StartDate, date.EndDate, pageNumber, pageSize, search);

                return new ServiceResponse<IPagedList<SeatManagementDTO>>
                {
                    Object = agents
                };
            });
        }



        [HttpGet]
        [Route("GetAgentBooking/{AgentId}")]
        public async Task<IServiceResponse<List<AgentDTO>>> AgentBookingDetail(int AgentId)
        {
            return await HandleApiOperationAsync(async () => {
                var details = await _agntSvc.AgentBookingDetail(AgentId);

                return new ServiceResponse<List<AgentDTO>>
                {
                    Object = details
                };
            });
        }
    }
}