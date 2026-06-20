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
    public class AgentCommissionController : BaseController
    {
        private readonly IAgentCommissionService _agntCommSvc;

        public AgentCommissionController(IAgentCommissionService agntCommSvc)
        {
            _agntCommSvc = agntCommSvc;
        }

        [HttpPost]
        [Route("Add")]
        public async Task<IServiceResponse<bool>> AddCommission(AgentCommissionDTO comm)
        {
            return await HandleApiOperationAsync(async () => {
                await _agntCommSvc.AddAgentComm(comm);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("Update/{id}")]
        public async Task<IServiceResponse<bool>> UpdateCommission(int id, AgentCommissionDTO comm)
        {
            return await HandleApiOperationAsync(async () => {
                await _agntCommSvc.UpdateAgentComm(comm);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("Get/{id}")]
        public async Task<IServiceResponse<AgentCommissionDTO>> GetCommissionById(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var comm = await _agntCommSvc.GetCommission(id);

                return new ServiceResponse<AgentCommissionDTO>
                {
                    Object = comm
                };
            });
        }

        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        [Route("Get/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<AgentCommissionDTO>>> GetLocations(int pageNumber = 1,
            int pageSize = WebConstants.DefaultPageSize, string query = null)
        {
            return await HandleApiOperationAsync(async () => {
                var comms = await _agntCommSvc.GetAll(pageNumber, pageSize, query);

                return new ServiceResponse<IPagedList<AgentCommissionDTO>>
                {
                    Object = comms
                };
            });
        }

        [HttpGet]
        [Route("GetCommission")]
        public async Task<IServiceResponse<AgentCommissionDTO>> GetCommissionById()
        {
            return await HandleApiOperationAsync(async () => {
                var comm = _agntCommSvc.GetCommission();

                return new ServiceResponse<AgentCommissionDTO>
                {
                    Object = comm
                };
            });
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public async Task<IServiceResponse<bool>> DeleteLocation(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _agntCommSvc.DeleteComm(id);

                return new ServiceResponse<bool>(true);
            });
        }
    }
}