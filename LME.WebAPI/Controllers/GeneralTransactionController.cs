using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LME.WebAPI.Controllers
{
    [Authorize]
    public class GeneralTransactionController : BaseController
    {
        private readonly IGeneralTransactionService _genTranSvc;
        public GeneralTransactionController(IGeneralTransactionService genTranSvc)
        {
            _genTranSvc = genTranSvc;
        }

        [HttpPost]
        [Route("Add")]
        public async Task<ServiceResponse<bool>> AddTransaction(GeneralTransactionDTO model)
        {
            return await HandleApiOperationAsync(async () => {
                await _genTranSvc.CreateTransaction(model);
                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetAll")]
        [Route("GetAll/{pageNumber}/{pageSize}")]
        [Route("GetAll/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<GeneralTransactionDTO>>> GetAll(
            int pageNumber = 1,
            int pageSize = WebConstants.DefaultPageSize,
            string query = null)
        {
            return await HandleApiOperationAsync(async () => {
                IPagedList<GeneralTransactionDTO> report;

                report = await _genTranSvc.GetAllTransaction(pageNumber, pageSize, query);

                return new ServiceResponse<IPagedList<GeneralTransactionDTO>>
                {
                    Object = report
                };
            });
        }

        [HttpGet]
        [Route("GetTransaction/{id}")]
        public async Task<ServiceResponse<GeneralTransactionDTO>> GetTransactionById(Guid id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var report = await _genTranSvc.GetTransactionById(id);

                return new ServiceResponse<GeneralTransactionDTO>
                {
                    Object = report
                };
            });
        }

        [HttpPut]
        [Route("Edit/{id}")]
        public async Task<ServiceResponse<bool>> EditReport(Guid id, GeneralTransactionDTO model)
        {
            return await HandleApiOperationAsync(async () => {
                await _genTranSvc.EditTransaction(id, model);
                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("Deactivate/{id}")]
        public async Task<ServiceResponse<bool>> EditReport(Guid id)
        {
            return await HandleApiOperationAsync(async () => {
                await _genTranSvc.Deactivate(id);
                return new ServiceResponse<bool>(true);
            });
        }
    }
}