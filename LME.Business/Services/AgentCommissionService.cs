using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using IPagedList;

namespace LME.Business.Services
{
    public interface IAgentCommissionService
    {
        Task AddAgentComm(AgentCommissionDTO commission);
        Task UpdateAgentComm(AgentCommissionDTO commission);
        Task<IPagedList<AgentCommissionDTO>> GetAll(int pageNumber, int pageSize, string search);
        Task<AgentCommissionDTO> GetCommission(int id);
        Task DeleteComm(int id);
        AgentCommissionDTO GetCommission();
    }
    public class AgentCommissionService : IAgentCommissionService
    {
        private readonly IRepository<AgentCommission> _agntComRepo;
        private readonly IRepository<Agent> _agentRepo;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        public AgentCommissionService(IRepository<AgentCommission> agntComRepo, IRepository<Agent> agentRepo, IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork)
        {
            _agntComRepo = agntComRepo;
            _agentRepo = agentRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
        }

        public async Task AddAgentComm(AgentCommissionDTO commission)
        {
            if (commission == null)
                throw await _serviceHelper.GetExceptionAsync("Invalid Data");

            var agntcomm = new AgentCommission
            {
                Value = commission.Value,
                Discount = commission.Discount,
                AgentId = commission.AgentId
            };

            _agntComRepo.Insert(agntcomm);
            _unitOfWork.SaveChanges();
        }

        public async Task DeleteComm(int id)
        {
            if(id == 0)
                throw await _serviceHelper.GetExceptionAsync("Invalid Data");

            _agntComRepo.Delete(id);
            _unitOfWork.SaveChanges();
        }

        public async Task<IPagedList<AgentCommissionDTO>> GetAll(int pageNumber, int pageSize, string search)
        {
            var commission = from comm in _agntComRepo.GetAll()
                             join agnt in _agentRepo.GetAll() on comm.AgentId equals agnt.Id
                            where string.IsNullOrWhiteSpace(search)
                             select new AgentCommissionDTO
                             {
                                 Id = comm.Id,
                                 Value = comm.Value,
                                 Discount = comm.Discount,
                                 AgentName = agnt.CompanyName
                             };


            if (commission == null)
                throw await _serviceHelper.GetExceptionAsync("No Commission");

            return commission.ToPagedList(pageNumber, pageSize);             
        }

        public async Task<AgentCommissionDTO> GetCommission(int id)
        {
            var comm = _agntComRepo.Get(id);

            if (comm == null)
            {
                throw await _serviceHelper.GetExceptionAsync("Data Not Available");
            }

            return new AgentCommissionDTO
            {
                Id = comm.Id,
                Value = comm.Value,
                Discount = comm.Discount,
                AgentId = comm.AgentId
            };
        }

        public AgentCommissionDTO GetCommission()
        {
            var comm = from com in _agntComRepo.GetAll()
                       select new AgentCommissionDTO
                       {
                           Id = com.Id,
                           Value = com.Value,
                           Discount = com.Discount
                       };

            return comm.FirstOrDefault();
        }

        public async Task UpdateAgentComm(AgentCommissionDTO commission)
        {
            if(commission == null)
                throw await _serviceHelper.GetExceptionAsync("Invalid Data");

            var comm = _agntComRepo.Get(commission.Id);

            if (commission == null)
                throw await _serviceHelper.GetExceptionAsync("Invalid Data");

            comm.Value = commission.Value;
            comm.Discount = commission.Discount;

            _agntComRepo.Update(comm);
            _unitOfWork.SaveChanges();
        }
    }
}
