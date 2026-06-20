using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Entities;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LME.WebAPI.Controllers
{
    public class WorkshopController : BaseController
    {
        private readonly IUserService _userSvc;
        private readonly IRoleService _roleSvc;
        private readonly IWorkshopService _workshopService;
        private readonly ITerminalService _terminalSvc;
        public WorkshopController(IUserService userSvc, IRoleService roleSvc, IWorkshopService workshopService, ITerminalService terminalSvc)
        {
            _userSvc = userSvc;
            _roleSvc = roleSvc;
            _workshopService = workshopService;
            _terminalSvc = terminalSvc;
        }
        [HttpPost]
        [Route("Add")]
        public async Task<ServiceResponse<int>> AddWorkshop(WorkshopDTO model)
        {
            //var terminal = await _terminalSvc.GetLoginEmployeeTerminal(CurrentUser.UserName);
            model.CreatorUserId = CurrentUser.Id;
            model.LastModifierUserId = CurrentUser.Id;
            return await HandleApiOperationAsync(async () => {
                var resp = await _workshopService.CreateWorkshop(model);
                return new ServiceResponse<int>(resp);
            });
        }
        [HttpGet]
        [Route("Get/{Id}")]
        public async Task<ServiceResponse<WorkshopDTO>> GetWorkshopById(int Id)
        {
            return default;
        }
        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        //[Route("Get/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<WorkshopDTO>>> GetWorkshops(int pageNumber = 1,
            int pageSize = WebConstants.DefaultPageSize/*, DateModel query = null*/)
        {
            return await HandleApiOperationAsync(async () => {
                var workshops = await _workshopService.GetWorkshops(pageNumber, pageSize,null);

                return new ServiceResponse<IPagedList<WorkshopDTO>>
                {
                    Object = workshops
                };
            });
        }
        [HttpPost]
        [Route("PostSearchModel")]
        [Route("PostSearchModel/{pageNumber}/{pageSize}")]
        [Route("PostSearchModel/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<WorkshopDTO>>> GetWorkshopsBySearchModel(int pageNumber = 1,
            int pageSize = WebConstants.DefaultPageSize, DateModel query = null)
        {

            return await HandleApiOperationAsync(async () => {
                var workshops = await _workshopService.GetWorkshops(pageNumber, pageSize, query);

                return new ServiceResponse<IPagedList<WorkshopDTO>>
                {
                    Object = workshops
                };
            });
        }
        [HttpPost]
        [Route("Update")]
        public async Task<ServiceResponse<WorkshopDTO>> UpdateWorkshop(WorkshopDTO model)
        {//not implemented!
            if (model.Id == 0) { return null; }
            return default;
        }
        [HttpGet]
        [Route("release/{vehicleId}/{terminalId}/{note}")]
        public async Task<ServiceResponse<bool>> Release(int vehicleId, int terminalId, string note)
        {
            var model = new WorkshopDTO
            {
                LastModifierUserId = CurrentUser.Id,
                VehicleId = vehicleId,
                ReleaseLocationId = terminalId,
                ReleaseUserId = CurrentUser.Id,
                ReleaseNote = note
            };
            return await HandleApiOperationAsync(async () => {
                bool resp = await _workshopService.ReleaseWorkshopBus(model);
                return new ServiceResponse<bool>(resp);
            });
        }
    }
}