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
    public class MechanicController : BaseController
    {
        private readonly IMechanicService _Mechanic;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public MechanicController(IMechanicService Mechanic, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _Mechanic = Mechanic;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region Mechanic
        [HttpPost]
        [Route("AddMechanic")]
        public async Task<IServiceResponse<bool>> AddMechanic(Mechanic model)
        {
            return await HandleApiOperationAsync(async () => {
                await _Mechanic.AddMechanic(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllMechanic")]
        [Route("GetAllMechanic/{pageNumber}/{pageSize}")]
        [Route("GetAllMechanic/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<Mechanic>>> GetAllMechanic(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () => {

                var Mechanic = await _Mechanic.GetAllMechanic(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<Mechanic>>
                {
                    Object = Mechanic
                };
            });
        }

        [HttpGet]
        [Route("GetMechanic/{id}")]
        public async Task<IServiceResponse<Mechanic>> GetMechanic(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var Mechanic = await _Mechanic.GetMechanic(id);

                return new ServiceResponse<Mechanic>
                {
                    Object = Mechanic
                };
            });
        }

        [HttpPut]
        [Route("UpdateMechanic/{id}")]
        public async Task<IServiceResponse<bool>> UpdateMechanic(Mechanic model, int Id)
        {
            return await HandleApiOperationAsync(async () => {
                await _Mechanic.UpdateMechanic(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteMechanic/{id}")]
        public async Task<IServiceResponse<bool>> DeleteMechanic(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _Mechanic.DeleteMechanic(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}