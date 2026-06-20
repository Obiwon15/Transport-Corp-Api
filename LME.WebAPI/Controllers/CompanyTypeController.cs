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
    public class CompanyTypesController : BaseController
    {
        private readonly ICompanyTypeService _CompanyTypes;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userManagerSvc;

        public CompanyTypesController(ICompanyTypeService CompanyTypes, IServiceHelper serviceHelper, IUserService userManagerSvc)
        {
            _CompanyTypes = CompanyTypes;
            _serviceHelper = serviceHelper;
            _userManagerSvc = userManagerSvc;
        }

        #region CompanyTypes
        [HttpPost]
        [Route("AddCompanyType")]
        public async Task<IServiceResponse<bool>> AddCompanyType(CompanyTypes model)
        {
            return await HandleApiOperationAsync(async () => {
                await _CompanyTypes.AddCompanyType(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAllCompanyTypes")]
        [Route("GetAllCompanyTypes/{pageNumber}/{pageSize}")]
        [Route("GetAllCompanyTypes/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<CompanyTypes>>> GetAllCompanyTypes(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () => {

                var CompanyTypes = await _CompanyTypes.GetAllCompanyType(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<CompanyTypes>>
                {
                    Object = CompanyTypes
                };
            });
        }

        [HttpGet]
        [Route("GetCompanyType/{id}")]
        public async Task<IServiceResponse<CompanyTypes>> GetCompanyType(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var CompanyTypes = await _CompanyTypes.GetCompanyType(id);

                return new ServiceResponse<CompanyTypes>
                {
                    Object = CompanyTypes
                };
            });
        }

        [HttpPut]
        [Route("UpdateCompanyType/{id}")]
        public async Task<IServiceResponse<bool>> UpdateCompanyType(CompanyTypes model, int Id)
        {
            return await HandleApiOperationAsync(async () => {
                await _CompanyTypes.UpdateCompanyType(model, Id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("DeleteCompanyType/{id}")]
        public async Task<IServiceResponse<bool>> DeleteCompanyType(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _CompanyTypes.DeleteCompanyType(id);

                return new ServiceResponse<bool>(true);

            });
        }
        #endregion


    }
}