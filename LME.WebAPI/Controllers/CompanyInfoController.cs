using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LME.WebAPI.Controllers
{
    [Authorize]

    public class CompanyInfoController : BaseController
    {
        private readonly ICompanyInfo _companyInfo;

        public CompanyInfoController(ICompanyInfo companyInfo)
        {
            _companyInfo = companyInfo;
        }


        [HttpPost]
        [Route("Add")]
        public async Task<IServiceResponse<bool>> AddCompanyInfo(CompanyInfoDTO companyInfo)
        {
            return await HandleApiOperationAsync(async () => {
                await _companyInfo.AddCompanyInfo(companyInfo) ;

                return new ServiceResponse<bool>(true);

            });
        }

        [HttpPut]
        [Route("Update/{id}")]
        public async Task<IServiceResponse<bool>> UpdateCompanyInfo(int id, CompanyInfoDTO companyInfo)
        {
            return await HandleApiOperationAsync(async () => {
                await _companyInfo.UpdateCompanyInfo(id, companyInfo);

                return new ServiceResponse<bool>(true);
            });
        }


        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        [Route("Get/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<CompanyInfoDTO>>> GetcompanyInfo(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string query = null)
        {
            return await HandleApiOperationAsync(async () => {
                var info = await _companyInfo.GetcompanyInfo(pageNumber, pageSize, query);

                return new ServiceResponse<IPagedList<CompanyInfoDTO>>
                {
                    Object = info
                };
            });
        }

        [HttpGet]
        [Route("Get/{id}")]
        public async Task<IServiceResponse<CompanyInfoDTO>> GetcompanyInfoById(int id)
        {
            return await HandleApiOperationAsync(async () => {
                var info = await _companyInfo.GetcompanyInfoById(id);

                return new ServiceResponse<CompanyInfoDTO>
                {
                    Object = info
                };
            });
        }

        [HttpGet]
        [Route("GetcompanyInfoA")]
        public async Task<IServiceResponse<CompanyInfoDTO>> GetcompanyInfoA()
        {
            return await HandleApiOperationAsync(async () => {
                var info = await _companyInfo.GetcompanyInfoA();

                return new ServiceResponse<CompanyInfoDTO>
                {
                    Object = info
                };
            });
        }


        [HttpDelete]
        [Route("Delete/{id}")]
        public async Task<IServiceResponse<bool>> DeleteCompanyInfo(int id)
        {
            return await HandleApiOperationAsync(async () => {
                await _companyInfo.RemoveCompanyInfo(id);

                return new ServiceResponse<bool>(true);
            });
        }
    }
}

