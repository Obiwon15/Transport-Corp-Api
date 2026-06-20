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
    public interface IAgentLoctionService
    {
        Task AddLocation(AgentLocationDTO agentLocation);
        Task<AgentLocationDTO> GetAgentLocationById(int id);
        Task<IPagedList<AgentLocationDTO>> GetAllAgentLocations(int pageNumber, int pageSize, string search);
        Task UpdateAgentLocation(AgentLocationDTO agentLocation);
        Task DeleteLocation(int id);
    }
    public class AgentLocationService : IAgentLoctionService
    {
        private readonly IRepository<AgentLocation> _agntLocRepo;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        public AgentLocationService(IRepository<AgentLocation> agntLocRepo, IServiceHelper serviceHelper,
            IUnitOfWork unitOfWork)
        {
            _agntLocRepo = agntLocRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
        }

        private async Task<bool> IsValidLocation(int id)
        {
            return await _agntLocRepo.ExistAsync(x => x.Id == id);
        }
        public async Task AddLocation(AgentLocationDTO agentLocation)
        {
            if (agentLocation == null)
                throw await _serviceHelper.GetExceptionAsync("Invalid Data");

            var agentLoc = new AgentLocation
            {
                IsActive = agentLocation.IsActive,
                Name = agentLocation.Name
            };

            _agntLocRepo.Insert(agentLoc);

            _unitOfWork.SaveChanges();
        }

        public async Task DeleteLocation(int id)
        {
            if (id == 0)
                throw await _serviceHelper.GetExceptionAsync("Invalid Record");

            if(await _agntLocRepo.GetAsync(id) == null)
                throw await _serviceHelper.GetExceptionAsync("Record does not Exist");

            _agntLocRepo.Delete(id);
            _unitOfWork.SaveChanges();
        }

        public async Task<AgentLocationDTO> GetAgentLocationById(int id)
        {
            var location = await _agntLocRepo.GetAsync(id);

            if(location == null)
                throw await _serviceHelper.GetExceptionAsync("Record does not Exist");

            return new AgentLocationDTO {
                Id = location.Id,
                Name = location.Name
            };
        }

        public async Task<IPagedList<AgentLocationDTO>> GetAllAgentLocations(int pageNumber, int pageSize, string search)
        {
            var locations = from loction in _agntLocRepo.GetAll()
                            where string.IsNullOrWhiteSpace(search) ||
                            (loction.Name.Contains(search))
                            select new AgentLocationDTO
                            {
                                Id = loction.Id,
                                Name = loction.Name,
                                IsActive = loction.IsActive
                            };


            if (locations == null)
                throw await _serviceHelper.GetExceptionAsync("No Location");

            return locations.ToPagedList(pageNumber, pageSize);
        }

        public async Task UpdateAgentLocation(AgentLocationDTO agentLocation)
        {
            if (!await IsValidLocation(agentLocation.Id))
                throw await _serviceHelper.GetExceptionAsync("Data Not Valid");

            var location = await _agntLocRepo.GetAsync(agentLocation.Id);

            location.Name = agentLocation.Name;
            location.IsActive = agentLocation.IsActive;

            _agntLocRepo.Update(location);
            _unitOfWork.SaveChanges();
        }
    }
}
