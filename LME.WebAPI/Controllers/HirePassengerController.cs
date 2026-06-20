using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;

namespace LME.WebAPI.Controllers
{
    public class HirePassengerController : BaseController
    {
        private readonly IHirePassengerService _hirePassenger;
        public HirePassengerController(IHirePassengerService hirePassenger)
        {
            _hirePassenger = hirePassenger;
        }

        [HttpPost]
        [Route("Add")]
        public async Task<ServiceResponse<bool>> AddPassenger(HirePassengerDTO hire)
        {
            //var terminal = await _terminalSvc.GetEmployeeTerminal(CurrentUser.Id);
            //hire.UserLocationId = terminal[0].Id;
            return await HandleApiOperationAsync(async () => {
                await _hirePassenger.AddPassenger(hire);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("Update")]
        public async Task<ServiceResponse<bool>> UpdatePassenger(HirePassengerDTO hire)
        {
            //var terminal = await _terminalSvc.GetEmployeeTerminal(CurrentUser.Id);
            //hire.UserLocationId = terminal[0].Id;
            return await HandleApiOperationAsync(async () => {
                await _hirePassenger.UpdatePassenger(hire);

                return new ServiceResponse<bool>(true);
            });
        }


        [HttpGet]
        [Route("Get/{id}")]
        public async Task<ServiceResponse<List<HirePassengerDTO>>> GetHireVehiclePassengers(Guid id)
        {
            return await HandleApiOperationAsync(async () => {
                var hire = await _hirePassenger.GetHireDetailsByHireId(id);

                return new ServiceResponse<List<HirePassengerDTO>>
                {
                    Object = hire
                };
            });
        }

        [HttpGet]
        [Route("GetPassenger/{id}")]
        public async Task<ServiceResponse<HirePassengerDTO>> GetHirePassengerById(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var hire = await _hirePassenger.GetHirePassengerId(id);

                return new ServiceResponse<HirePassengerDTO>
                {
                    Object = hire
                };
            });
        }

        [HttpGet]
        [Route("PrintManifest/{hireTripId}")]
        public async Task<ServiceResponse<HireManifestViewModel>> PrintManifest(Guid hireTripId)
        {
            //var user = CurrentUser.UserName;
            return await HandleApiOperationAsync(async () => {
                var hire = await _hirePassenger.Printmanifest(hireTripId, "user");

                return new ServiceResponse<HireManifestViewModel>
                {
                    Object = hire
                };
            });
        }

        [HttpDelete]
        [Route("DeletePassenger/{id}")]
        public async Task<ServiceResponse<bool>> DeletePass(int id)
        {
            return await HandleApiOperationAsync(async () => {
                 await _hirePassenger.DeletePassenger(id);

                return new ServiceResponse<bool>
                {
                    Object = true
                };
            });
        }

    }
}