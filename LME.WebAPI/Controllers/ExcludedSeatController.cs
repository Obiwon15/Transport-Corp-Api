using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LME.WebAPI.Controllers
{
    [Authorize]
    public class ExcludedSeatController : BaseController
    {
        private readonly IExcludedSeatService _ExcludedSeat;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public ExcludedSeatController(IExcludedSeatService ExcludedSeat, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _ExcludedSeat = ExcludedSeat;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region Excluded Seat
        [HttpPost]
        [Route("AddExcludedSeat")]
        public async Task<IServiceResponse<bool>> AddExcludedSeat(ExcludedSeat model)
        {
            return await HandleApiOperationAsync(async () => {
                await _ExcludedSeat.AddExcludedSeat(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllExcludedSeat")]
        [Route("GetAllExcludedSeat/{pageNumber}/{pageSize}")]
        [Route("GetAllExcludedSeat/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<ExcludedSeat>>> GetAllExcludedSeat(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () => {

                var ExcludedSeat = await _ExcludedSeat.GetAllExcludedSeat(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<ExcludedSeat>>
                {
                    Object = ExcludedSeat
                };
            });
        }

        [HttpGet]
        [Route("GetExcludedSeat/{id}")]
        public async Task<IServiceResponse<ExcludedSeat>> GetExcludedSeat(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var ExcludedSeat = await _ExcludedSeat.GetExcludedSeat(id);

                return new ServiceResponse<ExcludedSeat>
                {
                    Object = ExcludedSeat
                };
            });
        }

        [HttpPut]
        [Route("UpdateExcludedSeat/{id}")]
        public async Task<IServiceResponse<bool>> UpdateExcludedSeat(ExcludedSeat model, int Id)
        {
            return await HandleApiOperationAsync(async () => {
                await _ExcludedSeat.UpdateExcludedSeat(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteExcludedSeat/{id}")]
        public async Task<IServiceResponse<bool>> DeleteExcludedSeat(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _ExcludedSeat.DeleteExcludedSeat(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


       


    }
}