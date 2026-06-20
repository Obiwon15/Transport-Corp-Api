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
    public class HireBusController : BaseController
    {
        private readonly IHireBusService _hireBusService;
        private readonly ITerminalService _terminalSvc;
        public HireBusController(IHireBusService hireBusService, ITerminalService terminalSvc)
        {
            _hireBusService = hireBusService;
            _terminalSvc = terminalSvc;
        }

        [HttpPost]
        [Route("Add")]
        public async Task<ServiceResponse<bool>> AddHireVehicle(HireBusDTO hire)
        {
            //var terminal = await _terminalSvc.GetEmployeeTerminal(CurrentUser.Id);
            //hire.UserLocationId = terminal[0].Id;
            var terminal = await _terminalSvc.GetLoginEmployeeTerminal(CurrentUser.UserName);
            hire.UserLocationId = terminal.Id;
            hire.userId = CurrentUser.Id;
            return await HandleApiOperationAsync(async () => {
                await _hireBusService.HireABus(hire);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        [Route("Get/{pageNumber}/{pageSize}/{query}")]
        public async Task<ServiceResponse<IPagedList<HireBusDTO>>> GetHireVehicles(
            int pageNumber = 1,
            int pageSize = WebConstants.DefaultPageSize,
            string query = null)
        {
            return await HandleApiOperationAsync(async () =>
            {
                IPagedList<HireBusDTO> hires;

                hires = await _hireBusService.GetAllHiredBuses(pageNumber, pageSize, query);

                return new ServiceResponse<IPagedList<HireBusDTO>>
                {
                    Object = hires
                };

            });
        }

        [HttpPost]
        [Route("Update")]
        public async Task<ServiceResponse<bool>> UpdateHireVehicle(HireBusDTO hire)
        {
            var terminal = await _terminalSvc.GetLoginEmployeeTerminal(CurrentUser.UserName);
            hire.UserLocationId = terminal.Id;
            return await HandleApiOperationAsync(async () => {
                await _hireBusService.UpdateHire(hire);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("Get/{id}")]
        public async Task<ServiceResponse<HireBusDTO>> GetHireVehicleById(Guid id)
        {
            return await HandleApiOperationAsync(async () => {
                var hire = await _hireBusService.GetHireDetailsById(id);

                return new ServiceResponse<HireBusDTO>
                {
                    Object = hire
                };
            });
        }

        [HttpGet]
        [Route("GetByTerminalId/{terminalId}")]
        public async Task<ServiceResponse<List<HireBusDTO>>> GetHireVehicleByTerminalId(int terminalId)
        {
            return await HandleApiOperationAsync(async () => {
                var hire = await _hireBusService.GetHireDetailsByTerminalId(terminalId);

                return new ServiceResponse<List<HireBusDTO>>
                {
                    Object = hire
                };
            });
        }
    }
}