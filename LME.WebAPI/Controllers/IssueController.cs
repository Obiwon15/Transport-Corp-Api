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
    public class IssueController : BaseController
    {
        private readonly IIssueService _Issue;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public IssueController(IIssueService Issue, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _Issue = Issue;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region Issue
        [HttpPost]
        [Route("AddIssue")]
        public async Task<IServiceResponse<bool>> AddIssue(Issue model)
        {
            return await HandleApiOperationAsync(async () => {
                await _Issue.AddIssue(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllIssue")]
        [Route("GetAllIssue/{pageNumber}/{pageSize}")]
        [Route("GetAllIssue/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<Issue>>> GetAllIssue(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () => {

                var Issue = await _Issue.GetAllIssue(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<Issue>>
                {
                    Object = Issue
                };
            });
        }

        [HttpGet]
        [Route("GetIssue/{id}")]
        public async Task<IServiceResponse<Issue>> GetIssue(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var Issue = await _Issue.GetIssue(id);

                return new ServiceResponse<Issue>
                {
                    Object = Issue
                };
            });
        }

        [HttpPut]
        [Route("UpdateIssue/{id}")]
        public async Task<IServiceResponse<bool>> UpdateIssue(Issue model, int Id)
        {
            return await HandleApiOperationAsync(async () => {
                await _Issue.UpdateIssue(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteIssue/{id}")]
        public async Task<IServiceResponse<bool>> DeleteIssue(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _Issue.DeleteIssue(id);

                return new ServiceResponse<bool>(true);

            });
        }

        [HttpGet]
        [Route("GetIssueByDepartment/{id}")]
        public ServiceResponse<IEnumerable<Issue>> GetIssueByDepartment(int id)
        {

            var bins = _Issue.GetIssueByDepartment(id);

            return new ServiceResponse<IEnumerable<Issue>>
            {
                Object = bins
            };

        }
        #endregion


    }
}