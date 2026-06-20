using LME.Core.Domain.DataTransferObjects;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LME.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using LME.Core.Exceptions;
using IPagedList;
namespace LME.Business.Services
{
    public interface IWorkshopService
    {
        Task<int> CreateWorkshop(WorkshopDTO workshop);
        Task<IPagedList<WorkshopDTO>> GetWorkshops(int pageNumber, int pageSize, DateModel query);
        Task<WorkshopDTO> GetWorkshopById(int Id);
        Task<bool> ReleaseWorkshopBus(WorkshopDTO ws);
    }
    public class WorkshopService : IWorkshopService
    {
        private readonly IRepository<Workshop> _repo;
        private readonly IRepository<Vehicle> _VehicleRepo;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;

        public WorkshopService(IRepository<Workshop> repo, IServiceHelper serviceHelper, IUnitOfWork unitOfWork, IRepository<Vehicle> VehicleRepo)
        {
            _repo = repo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _VehicleRepo = VehicleRepo;
        }
        public async Task<int> CreateWorkshop(WorkshopDTO workshop)
        {
            var ws = new Workshop
            {
                CreationTime = DateTime.Now,
                CreatorUserId = workshop.CreatorUserId,
                LastModificationTime = DateTime.Now,
                LastModifierUserId = workshop.LastModifierUserId,
                VehicleStatus = VehicleStatus.InWorkshop,
                VehicleId = workshop.VehicleId,
                VehicleLocationId = workshop.VehicleLocationId,
                WorkshopLocationId = workshop.WorkshopLocationId,
                WorkshopStatus = true,
                WorkshopNote = workshop.WorkshopNote
            };
            int Id = await _repo.InsertAndGetIdAsync(ws);
            await _unitOfWork.SaveChangesAsync();

            return Id;
        }
        public Task<IPagedList<WorkshopDTO>> GetWorkshops(int pageNumber, int pageSize, DateModel query)
        {
            IQueryable<Workshop> allWorkshop = _repo.GetAll();
            var workshops = from ws in allWorkshop 
                         select new WorkshopDTO
                         {
                             CreationTime = ws.CreationTime,
                             CreatorUserId = ws.CreatorUserId,
                             DeleterUserId = ws.DeleterUserId,
                             DeletionTime = ws.DeletionTime,
                             Id = ws.Id,
                             IsDeleted = ws.IsDeleted,
                             LastModificationTime = ws.LastModificationTime,
                             LastModifierUserId = ws.LastModifierUserId,
                             VehicleStatus = ws.VehicleStatus,
                             VehicleId = ws.VehicleId,
                             VehicleLocationId = ws.VehicleLocationId,
                             WorkshopLocationId = ws.WorkshopLocationId,
                             WorkshopStatus = ws.WorkshopStatus,
                             ReleaseDate = ws.ReleaseDate,
                             ReleaseUserId = ws.ReleaseUserId,
                             WorkshopNote = ws.WorkshopNote,
                             ReleaseNote = ws.ReleaseNote
                         };

            if (query!= null)
            {
                if(query.StartDate != null && query.EndDate != null && query.Id != 0)
                {
                    workshops = workshops.Where(w => w.CreationTime >= query.StartDate && w.CreationTime <= query.EndDate && w.VehicleId==query.Id);
                }else if (query.StartDate != null && query.EndDate != null)
                {
                    workshops = workshops.Where(w => w.CreationTime >= query.StartDate && w.CreationTime <= query.EndDate);
                };
            }
            return workshops.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
        }
        public Task<WorkshopDTO> GetWorkshopById(int Id)
        {
            if(Id < 1) { return null; }
            var workshop = _repo.GetAll().Where(w => w.Id == Id).Select(ws => new WorkshopDTO
            {
                CreationTime = ws.CreationTime,
                CreatorUserId = ws.CreatorUserId,
                DeleterUserId = ws.DeleterUserId,
                DeletionTime = ws.DeletionTime,
                Id = ws.Id,
                IsDeleted = ws.IsDeleted,
                LastModificationTime = ws.LastModificationTime,
                LastModifierUserId = ws.LastModifierUserId,
                VehicleStatus = ws.VehicleStatus,
                VehicleId = ws.VehicleId,
                VehicleLocationId = ws.VehicleLocationId,
                WorkshopLocationId = ws.WorkshopLocationId,
                WorkshopStatus = ws.WorkshopStatus,
                ReleaseDate = ws.ReleaseDate,
                ReleaseUserId = ws.ReleaseUserId
            }).FirstOrDefault();

            return Task.FromResult(workshop);
        }
        public async Task<bool> ReleaseWorkshopBus(WorkshopDTO ws)
        {
            var vehicle = _VehicleRepo.Get(ws.VehicleId);
            var workshopBusDetail = _repo.GetAll().Where(W => W.VehicleId == vehicle.Id).FirstOrDefault();

            workshopBusDetail.LastModificationTime = DateTime.Now;
            workshopBusDetail.LastModifierUserId = ws.LastModifierUserId;
            workshopBusDetail.VehicleStatus = VehicleStatus.Idle;
            workshopBusDetail.WorkshopStatus = false;
            workshopBusDetail.ReleaseDate = DateTime.Now;
            workshopBusDetail.ReleaseUserId = ws.ReleaseUserId;
            if (ws.ReleaseLocationId != 0) { workshopBusDetail.ReleaseLocationId = ws.ReleaseLocationId; }
            workshopBusDetail.ReleaseNote = ws.ReleaseNote;
            await _repo.UpdateAsync(workshopBusDetail);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
