using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LME.WebAPI.Controllers
{
    [Authorize]
    public class SMSProfileController : BaseController
    {
        private readonly ISMSProfileService _smsProfileService;

        public SMSProfileController(ISMSProfileService smsProfileService)
        {
            _smsProfileService = smsProfileService;
        }

        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        [Route("Get/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<SMSProfileDTO>>> GetSMSProfiles(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string query = null)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var smsProfiles = await _smsProfileService.GetSMSProfiles(pageNumber, pageSize);

                return new ServiceResponse<IPagedList<SMSProfileDTO>>
                {
                    Object = smsProfiles
                };
            });
        }

        [HttpGet]
        [Route("Get/{id}")]
        public async Task<IServiceResponse<SMSProfileDTO>> GetSMSProfileById(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var smsProfile = await _smsProfileService.GetSMSProfileById(id);

                return new ServiceResponse<SMSProfileDTO>
                {
                    Object = smsProfile
                };
            });
        }

        [HttpPost]
        [Route("Add")]
        public async Task<IServiceResponse<bool>> AddSMSProfile(SMSProfileDTO smsProfile)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _smsProfileService.AddSMSProfile(smsProfile);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpPut]
        [Route("Update/{id}")]
        public async Task<IServiceResponse<bool>> UpdateSMSProfile(int id, SMSProfileDTO smsProfile)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _smsProfileService.UpdateSMSProfile(id, smsProfile);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public async Task<IServiceResponse<bool>> DeleteSMSProfile(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _smsProfileService.RemoveSMSProfile(id);

                return new ServiceResponse<bool>(true);
            });
        }
    }
}
