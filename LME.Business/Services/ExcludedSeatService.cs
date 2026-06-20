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
    public interface IExcludedSeatService
    {

        #region Excluded Seat
        Task AddExcludedSeat(ExcludedSeat model);
        Task<ExcludedSeat> GetExcludedSeat(int Id);
        Task<IPagedList<ExcludedSeat>> GetAllExcludedSeat(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateExcludedSeat(ExcludedSeat model, int Id);
        Task DeleteExcludedSeat(int Id);
        #endregion

        

    }
    public class ExcludedSeatService : IExcludedSeatService
    {

        
        private readonly IRepository<ExcludedSeat> _excludedSeatRepo;
        private readonly IRepository<BrandType> _brandTypeRepo;

        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        
        private readonly IUserService _userSvc;
        public ExcludedSeatService(
          
             IRepository<ExcludedSeat> excludedSeatRepo,
             IRepository<BrandType> brandTypeRepo,

            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            
            IUserService userSvc
            )
        {
            
            _excludedSeatRepo = excludedSeatRepo;
            _brandTypeRepo = brandTypeRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;
        }

        #region Excluded Seat
        public async Task AddExcludedSeat(ExcludedSeat model)
        {
            //model.Name = model.Name.Trim();
            //var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            //var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);



            _excludedSeatRepo.Insert(new ExcludedSeat
            {
                SeatNumber = model.SeatNumber
            });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteExcludedSeat(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _excludedSeatRepo.DeleteAsync(_excludedSeatRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<ExcludedSeat>> GetAllExcludedSeat(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {
                var excludedSeat =
                    from model in _excludedSeatRepo.GetAll()
                    //where string.IsNullOrWhiteSpace(searchTerm) // ||
                   // model.VendorTypeDescription.Contains(searchTerm)// ||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    //orderby model.CreationTime descending

                    select new ExcludedSeat
                    {
                        Id = model.Id,
                        SeatNumber = model.SeatNumber
                    };

                return await excludedSeat.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

       
        public async Task<ExcludedSeat> GetExcludedSeat(int Id)
        {
            var model = _excludedSeatRepo.FirstOrDefault(x => x.Id == Id);

            return new ExcludedSeat
            {
                Id = model.Id,
                SeatNumber = model.SeatNumber
            };
        }


        public async Task<bool> UpdateExcludedSeat(ExcludedSeat model, int Id)
        {
            var excludedSeat = _excludedSeatRepo.FirstOrDefault(x => x.Id == Id);

            //vendorType.Id = model.Id;
            excludedSeat.SeatNumber = model.SeatNumber;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
        #endregion

    }
}