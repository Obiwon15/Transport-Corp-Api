using IPagedList;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Data.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LME.Data.UnitOfWork;
using LME.Core.Exceptions;

namespace LME.Business.Services
{
    public interface IGeneralTransactionService
    {
        Task CreateTransaction(GeneralTransactionDTO transactionDTO);
        Task<IPagedList<GeneralTransactionDTO>> GetAllTransaction(int pageNumber, int pageSize, string query);
        Task EditTransaction(Guid id, GeneralTransactionDTO transactionDTO);
        Task<GeneralTransactionDTO> GetTransactionById(Guid id);
        Task Deactivate(Guid id);
    }
    public class GeneralTransactionService : IGeneralTransactionService
    {
        private readonly IRepository<GeneralTransaction, Guid> _genTrans;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmployeeService _empService;
        public GeneralTransactionService(IRepository<GeneralTransaction, Guid> genTrans,
            IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork,
            IEmployeeService empService)
        {
            _genTrans = genTrans;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _empService = empService;
        }

        public async Task CreateTransaction(GeneralTransactionDTO transactionDTO)
        {
            var getTransactedBy = await _empService.GetEmployeesByemailAsync(_serviceHelper.GetCurrentUserEmail());
            try
            {
                var newTransaction = new GeneralTransaction
                {
                    CreationTime = DateTime.Now,
                    CreatorUserId = _serviceHelper.GetCurrentUserId(),
                    IsActive = true,
                    IsDeleted = false,
                    PayTypeDiscription = transactionDTO.PayTypeDiscription,
                    TransactionType = transactionDTO.TransactionType,
                    TransactedBy = "" + getTransactedBy.LastName + "  " + getTransactedBy.FirstName + "",
                    TransactionDate = transactionDTO.TransactionDate,
                    TransactionAmount = transactionDTO.TransactionAmount,
                    TransDescription = transactionDTO.TransDescription
                };
                _genTrans.Insert(newTransaction);

                await _unitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                ex.Message.ToString();
            }
            
        }
        public async Task<GeneralTransactionDTO> GetTransactionById(Guid id)
        {
            var p = await _genTrans.GetAsync(id);

            if (p == null)
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.NULL_ENTRY_REJECTED);

            return new GeneralTransactionDTO
            {
                PayType = p.PayTypeDiscription.ToString(),
                PayTypeDiscription = p.PayTypeDiscription,
                Id = p.Id,
                CreationTime = p.CreationTime,
                CreatorUserId = p.CreatorUserId,
                IsActive = p.IsActive,
                TransactedBy = p.TransactedBy,
                TransactionAmount = p.TransactionAmount,
                TransactionDate = p.TransactionDate,
                TransactionType = p.TransactionType,
                TransType = p.TransactionType.ToString(),
                TransDescription = p.TransDescription
            };
        }
        public async Task EditTransaction(Guid id, GeneralTransactionDTO transactionDTO)
        {
            try
            {
                var report = await _genTrans.GetAsync(id);
                if (report == null)
                    throw await _serviceHelper.GetExceptionAsync(ErrorConstants.NULL_ENTRY_REJECTED);

                report.IsActive = transactionDTO.IsActive;
                report.PayTypeDiscription = transactionDTO.PayTypeDiscription;
                report.TransactionAmount = transactionDTO.TransactionAmount;
                report.LastModificationTime = DateTime.Now;
                report.TransactionType = transactionDTO.TransactionType;
                report.TransDescription = transactionDTO.TransDescription;
                report.LastModifierUserId = _serviceHelper.GetCurrentUserId();
                report.TransactionDate = transactionDTO.TransactionDate;

                await _unitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                ex.Message.ToString();
            }            
        }

        public Task<IPagedList<GeneralTransactionDTO>> GetAllTransaction(int pageNumber, int pageSize, string query)
        {
            var report = from p in _genTrans.GetAll()
                         where p.IsDeleted == false
                         where string.IsNullOrWhiteSpace(query) ||
                         p.PayTypeDiscription.ToString().Contains(query) ||
                         p.TransactionType.ToString().Contains(query)
                         orderby p.CreationTime ascending
                         select new GeneralTransactionDTO
                         {
                             PayType = p.PayTypeDiscription.ToString(),
                             PayTypeDiscription = p.PayTypeDiscription,
                             Id = p.Id,
                             CreationTime = p.CreationTime,
                             CreatorUserId = p.CreatorUserId,
                             IsActive = p.IsActive,
                             TransactedBy = p.TransactedBy,
                             TransactionAmount = p.TransactionAmount,
                             TransactionDate = p.TransactionDate,
                             TransactionType = p.TransactionType,
                             TransType = p.TransactionType.ToString(),
                             TransDescription = p.TransDescription
                         };

            return report.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task Deactivate(Guid id)
        {
            var report = await _genTrans.GetAsync(id);
            if (report == null)
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.NULL_ENTRY_REJECTED);

            report.IsActive = false;
            report.IsDeleted = true;
            report.DeleterUserId = _serviceHelper.GetCurrentUserId();
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
