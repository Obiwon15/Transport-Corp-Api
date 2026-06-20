using System;
using System.Collections.Generic;
using System.Text;
using IPagedList;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Domain.Entities.Enums;
using LME.Core.Domain.Extensions;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using LME.Core.Exceptions;
using LME.Core.Utils;
using LME.Data.efCore.Context;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using LME.Data.Utils.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace LME.Business.Services
{
    public interface IMechanicService
    {
       
        #region Mechanic
        Task AddMechanic(Mechanic model);
        Task<Mechanic> GetMechanic(int Id);
        Task<IPagedList<Mechanic>> GetAllMechanic(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateMechanic(Mechanic model, int Id);
        Task DeleteMechanic(int Id);
        #endregion

    

    }
    public class MechanicService : IMechanicService
    {

        
        private readonly IRepository<Mechanic> _MechanicRepo;

        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        
        private readonly IUserService _userSvc;
        public MechanicService(
          
             IRepository<Mechanic> MechanicRepo,
             IRepository<BrandType> brandTypeRepo,

            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            
            IUserService userSvc
            )
        {
            
            _MechanicRepo = MechanicRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;
        }

        #region Mechanic
        public async Task AddMechanic(Mechanic model)
        {
            model.Name = model.Name.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);



            _MechanicRepo.Insert(new Mechanic
            {
                Name = model.Name,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
            });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteMechanic(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _MechanicRepo.DeleteAsync(_MechanicRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<Mechanic>> GetAllMechanic(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {
                var Mechanic =
                    from model in _MechanicRepo.GetAll()
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.Name.Contains(searchTerm)// ||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new Mechanic
                    {
                        Id = model.Id,
                        Name = model.Name,
                    };

                return await Mechanic.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

       
        public async Task<Mechanic> GetMechanic(int Id)
        {
            var model = _MechanicRepo.FirstOrDefault(x => x.Id == Id);

            return new Mechanic
            {
                Id = model.Id,
                Name = model.Name,
            };
        }


        public async Task<bool> UpdateMechanic(Mechanic model, int Id)
        {
            var Mechanic = _MechanicRepo.FirstOrDefault(x => x.Id == Id);

            
            Mechanic.Name = model.Name;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
        #endregion

    }
}