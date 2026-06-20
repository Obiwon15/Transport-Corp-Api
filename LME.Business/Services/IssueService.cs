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
    public interface IIssueService
    {
       
        #region Issue
        Task AddIssue(Issue model);
        Task<Issue> GetIssue(int Id);
        Task<IPagedList<Issue>> GetAllIssue(int pageNumber, int pageSize, string searchTerm);
        Task<bool> UpdateIssue(Issue model, int Id);
        Task DeleteIssue(int Id);
        IEnumerable<Issue> GetIssueByDepartment(int id);
        #endregion

    }
    public class IssueService : IIssueService
    {

        
        private readonly IRepository<Issue> _IssueRepo;
        private readonly IRepository<Department> _departmentRepo;

        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        
        private readonly IUserService _userSvc;
        public IssueService(
          
             IRepository<Issue> IssueRepo,
             IRepository<Department> departmentRepo,

            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            
            IUserService userSvc
            )
        {
            
            _IssueRepo = IssueRepo;
            _departmentRepo = departmentRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;
        }

        #region Issue
        public async Task AddIssue(Issue model)
        {
            model.Name = model.Name.Trim();
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            _IssueRepo.Insert(new Issue
            {
                Name = model.Name,
                DepartmentId = model.DepartmentId,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId
            });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteIssue(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _IssueRepo.DeleteAsync(_IssueRepo.FirstOrDefault(x => x.Id == Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<Issue>> GetAllIssue(int pageNumber, int pageSize, string searchTerm)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var Issue =
                    from model in _IssueRepo.GetAll()
                    join department in _departmentRepo.GetAll() on model.DepartmentId equals department.Id
                    where model.CompanyId == currentUser.CompanyId

                    where string.IsNullOrWhiteSpace(searchTerm) ||
                    model.Name.Contains(searchTerm)// ||
                    //Warehouse.WarehouseCode.Contains(searchTerm)
                    orderby model.CreationTime descending

                    select new Issue
                    {
                        Id = model.Id,
                        Name = model.Name,
                        DepartmentName = department.Name,
                    };

                return await Issue.AsTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

       
        public async Task<Issue> GetIssue(int Id)
        {
            var model = _IssueRepo.FirstOrDefault(x => x.Id == Id);

            return new Issue
            {
                Id = model.Id,
                Name = model.Name,
            };
        }


        public async Task<bool> UpdateIssue(Issue model, int Id)
        {
            var Issue = _IssueRepo.FirstOrDefault(x => x.Id == Id);

            
            Issue.Name = model.Name;
            Issue.DepartmentId = model.DepartmentId;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public IEnumerable<Issue> GetIssueByDepartment(int id)
        {
            var bins = (from issue in _IssueRepo.GetAll()
                        join department in _departmentRepo.GetAll() on issue.DepartmentId equals department.Id
                        where issue.DepartmentId == id

                        select new Issue
                        {
                            Id = issue.Id,
                            Name = issue.Name,
                        });

            return bins;
        }
        #endregion

    }
}