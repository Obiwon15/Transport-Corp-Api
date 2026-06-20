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
    public class AgentLocationController : BaseController
    {
        private readonly IAgentLoctionService _agntLocSvc;
        public AgentLocationController(IAgentLoctionService agntLocSvc)
        {
            _agntLocSvc = agntLocSvc;
        }

        [HttpPost]
        [Route("Add")]
        public async Task<IServiceResponse<bool>> AddLocation(AgentLocationDTO location)
        {
            return await HandleApiOperationAsync(async () => {
                await _agntLocSvc.AddLocation(location); 

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("Update/{id}")]
        public async Task<IServiceResponse<bool>> UpdateLocation(int id, AgentLocationDTO location)
        {
            return await HandleApiOperationAsync(async () => {
                await _agntLocSvc.UpdateAgentLocation(location);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        [Route("Get/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<AgentLocationDTO>>> GetLocations(int pageNumber = 1,
            int pageSize = WebConstants.DefaultPageSize, string query = null)
        {
            return await HandleApiOperationAsync(async () => {
                var locations = await _agntLocSvc.GetAllAgentLocations(pageNumber, pageSize, query);

                return new ServiceResponse<IPagedList<AgentLocationDTO>>
                {
                    Object = locations
                };
            });
        }

        [HttpGet]
        [Route("Get/{id}")]
        public async Task<IServiceResponse<AgentLocationDTO>> GetLocationById(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var terminal = await _agntLocSvc.GetAgentLocationById(id);

                return new ServiceResponse<AgentLocationDTO>
                {
                    Object = terminal
                };
            });
        }
        [HttpDelete]
        [Route("Delete/{id}")]
        public async Task<IServiceResponse<bool>> DeleteLocation(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _agntLocSvc.DeleteLocation(id);

                return new ServiceResponse<bool>(true);
            });
        }
    }
}