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
    public interface ICompanyTypeService
    {

        #region CompanyType
        Task AddCompanyType(CompanyTypes model);
        Task<CompanyTypes> GetCompanyType(int Id);
        Task<IPagedList<CompanyTypes>> GetAllCompanyType(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateCompanyType(CompanyTypes model, int Id);
        Task DeleteCompanyType(int Id);
        #endregion

    

    }
    public class CompanyTypeService : ICompanyTypeService
    {

        
        private readonly IRepository<CompanyTypes> _CompanyTypesRepo;

        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        
        private readonly IUserService _userSvc;
        public CompanyTypeService(
          
             IRepository<CompanyTypes> CompanyTypesRepo,
             IRepository<BrandType> brandTypeRepo,

            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            
            IUserService userSvc
            )
        {
            
            _CompanyTypesRepo = CompanyTypesRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;
        }

        #region CompanyTypes
        public async Task AddCompanyType(CompanyTypes model)
        {
            model.Name = model.Name.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);



            _CompanyTypesRepo.Insert(new CompanyTypes
            {
                Name = model.Name,
                Description = model.Description,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                
            });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteCompanyType(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _CompanyTypesRepo.DeleteAsync(_CompanyTypesRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<CompanyTypes>> GetAllCompanyType(int pageNumber, int pageSize, string searchTerm)
        {
            try
            {
                var CompanyTypess =
                    from model in _CompanyTypesRepo.GetAll()
                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.Name.Contains(searchTerm)// ||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new CompanyTypes
                    {
                        Id = model.Id,
                        Name = model.Name,
                        Description = model.Description
                    };

                return await CompanyTypess.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

       
        public async Task<CompanyTypes> GetCompanyType(int Id)
        {
            var model = _CompanyTypesRepo.FirstOrDefault(x => x.Id == Id);

            return new CompanyTypes
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description
            };
        }


        public async Task<bool> UpdateCompanyType(CompanyTypes model, int Id)
        {
            var CompanyTypess = _CompanyTypesRepo.FirstOrDefault(x => x.Id == Id);

            
            CompanyTypess.Name = model.Name;
            CompanyTypess.Description = model.Description;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
        #endregion

    }
}