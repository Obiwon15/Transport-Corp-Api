using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LME.Core.Exceptions;
using IPagedList;

namespace LME.Business.Services
{
    public interface IHireBusService
    {
        Task HireABus(HireBusDTO hiredetails);
        Task<IPagedList<HireBusDTO>> GetAllHiredBuses(int pageNumber, int pageSize, string query);
        Task<List<HireBusDTO>> GetAllHiredBusesByTerminal(int terminalId);
        Task<List<HireBusDTO>> GetHireBusByVehicleId(int vehicleId);
        Task<HireBusDTO> GetHireDetailsById(Guid id);
        Task UpdateHire(HireBusDTO hiredDetails);
        Task<List<HireBusDTO>> GetHireDetailsByTerminalId(int id);
    }
    public class HireBusService : IHireBusService
    {
        private readonly IRepository<Trip, Guid> _tripRepo;
        private readonly IRepository<HireBus, Guid> _repo;
        private readonly IRepository<VehicleTripRegistration, Guid> _vhlTripRepo;
        private readonly IRepository<Vehicle> _vhlRepo;
        private readonly IRepository<Driver> _drvRepo;
        private readonly IEmployeeService _employeeService;
        private readonly IRepository<Terminal> _trvRepo;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        public HireBusService(IRepository<HireBus, Guid> repo, IRepository<Vehicle> vhlRepo, IUnitOfWork unitOfWork,
            IEmployeeService employeeService, IRepository<Driver> drvRepo, IRepository<Terminal> trvRepo,
            IServiceHelper serviceHelper, IRepository<Trip, Guid> tripRepo, IRepository<VehicleTripRegistration, Guid> vhlTripRepo)
        {
            _repo = repo;
            _vhlRepo = vhlRepo;
            _unitOfWork = unitOfWork;
            _drvRepo = drvRepo;
            _trvRepo = trvRepo;
            _serviceHelper = serviceHelper;
            _employeeService = employeeService;
            _tripRepo = tripRepo;
            _vhlTripRepo = vhlTripRepo;
        }

        public  Task<IPagedList<HireBusDTO>> GetAllHiredBuses(int pageNumber, int pageSize, string query)
        {
            var hirebuses = QueriedHired();

            if (!string.IsNullOrEmpty(query))
                hirebuses = hirebuses.Where(
                    h => h.DriverName.Contains(query)
                    || h.DepartureAddress.Contains(query)
                    || h.DestinationAddress.Contains(query)
                    || h.DriverName.Contains(query)
                    || h.RegistrationNo.Contains(query)
                    || h.LocationName.Contains(query)
                    );

            return hirebuses.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
        }

        public IQueryable<HireBusDTO> QueriedHired()
        {
            var hiredbuses = from hire in _repo.GetAll()
                             join vehicle in _vhlRepo.GetAll()
                             on hire.VehicleId equals vehicle.Id
                             join driver in _drvRepo.GetAll()
                             on hire.DriverCode equals driver.Code
                             join terminal in _trvRepo.GetAll()
                             on hire.UserLocationId equals terminal.Id
                             select new HireBusDTO
                             {
                                 Id = hire.Id,
                                 DestinationAddress = hire.DestinationAddress,
                                 DepartureAddress = hire.DepartureAddress,
                                 DepartureDate = hire.DepartureDate,
                                 DriverCode = hire.DriverCode,
                                 DriverName = driver.Name,
                                 LocationName = terminal.Name,
                                 DepartureTerminalId = hire.DepartureTerminalId
                             };

            return hiredbuses;
        }

        public Task<List<HireBusDTO>> GetAllHiredBusesByTerminal(int terminalId)
        {
            var hiredbuses = from hire in _repo.GetAll()
                             join vehicle in _vhlRepo.GetAll()
                             on hire.VehicleId equals vehicle.Id
                             join driver in _drvRepo.GetAll()
                             on hire.DriverCode equals driver.Code
                             join terminal in _trvRepo.GetAll()
                             on hire.UserLocationId equals terminal.Id
                             where hire.UserLocationId == terminalId
                             select new HireBusDTO
                             {
                                 Id = hire.Id,
                                 DestinationAddress = hire.DestinationAddress,
                                 DepartureAddress = hire.DepartureAddress,
                                 DepartureDate = hire.DepartureDate,
                                 DriverCode = hire.DriverCode,
                                 DriverName = driver.Name,
                                 LocationName = terminal.Name,
                                 RegistrationNo = vehicle.RegistrationNumber,
                                 DepartureTerminalId = hire.DepartureTerminalId
                             };
            return hiredbuses.ToListAsync();
        }

        public Task<List<HireBusDTO>> GetHireBusByVehicleId(int vehicleId)
        {
            var hiredbuses = from hire in _repo.GetAll()
                             join vehicle in _vhlRepo.GetAll()
                             on hire.VehicleId equals vehicle.Id
                             join driver in _drvRepo.GetAll()
                             on hire.DriverCode equals driver.Code
                             join terminal in _trvRepo.GetAll()
                             on hire.UserLocationId equals terminal.Id
                             where hire.VehicleId == vehicleId
                             select new HireBusDTO
                             {
                                 Id = hire.Id,
                                 DestinationAddress = hire.DestinationAddress,
                                 DepartureAddress = hire.DepartureAddress,
                                 DepartureDate = hire.DepartureDate,
                                 DriverCode = hire.DriverCode,
                                 DriverName = driver.Name,
                                 LocationName = terminal.Name,
                                 DepartureTerminalId = hire.DepartureTerminalId
                             };
            return hiredbuses.ToListAsync();
        }

        public async Task<HireBusDTO> GetHireDetailsById(Guid id)
        {
            var hire = await _repo.GetAsync(id);

            if (hire == null)
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.NULL_ENTRY_REJECTED);

            return new HireBusDTO {
                Id = hire.Id,
                DestinationAddress = hire.DestinationAddress,
                DepartureAddress = hire.DepartureAddress,
                DepartureDate = hire.DepartureDate,
                DriverCode = hire.DriverCode,
                UserLocationId = hire.UserLocationId,
                VehicleId = hire.VehicleId,
                Amount = hire.Amount,
                DepartureTerminalId = hire.DepartureTerminalId,
                IsManifestPrinted = hire.IsManifestPrinted
            };
        }

        public async Task HireABus(HireBusDTO hiredetails)
        {
            if (hiredetails == null)
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.NULL_ENTRY_REJECTED);

            //update hire record
            if (hiredetails.Id != Guid.Empty)
            {
                var uhire = await _repo.GetAsync(hiredetails.Id);

                if (uhire != null)
                {
                    uhire.DriverCode = hiredetails.DriverCode;
                    uhire.DestinationAddress = hiredetails.DestinationAddress;
                    uhire.DepartureAddress = hiredetails.DepartureAddress;
                    uhire.DepartureDate = DateTime.Now.Date;
                    uhire.Amount = hiredetails.Amount;
                    uhire.DepartureTerminalId = hiredetails.DepartureTerminalId;


                    _repo.Update(uhire);

                    await _unitOfWork.SaveChangesAsync();
                    return;
                }
            }

            //create a trip
            var trip = new Trip
            {
                ParentRouteId = null,
                ParentTripId = null,
                ParentRouteDepartureTime = null,
                AvailableOnline = false,
                RouteId = 153//Hardcode alert!!!
            };

            var tripId = await _tripRepo.InsertAndGetIdAsync(trip);

            //create vehicle trip reg
            var vehTripReg = new VehicleTripRegistration
            {
                TripId = tripId,
                PhysicalBusRegistrationNumber = hiredetails.RegistrationNo,
                DepartureDate = DateTime.Now,
                IsVirtualBus = false,
                IsBusFull = true,
                IsBlownBus = false,
                ManifestPrinted = false,
                DriverCode = hiredetails.DriverCode,
                OriginalDriverCode = null,
                BookingTypeId = null
            };

            var vehTripRegId = await _vhlTripRepo.InsertAndGetIdAsync(vehTripReg);
            
            //create a hire 
            var hire = new HireBus
            {
                DepartureAddress = hiredetails.DepartureAddress,
                DestinationAddress = hiredetails.DestinationAddress,
                Amount = hiredetails.Amount,
                VehicleId = hiredetails.VehicleId,
                DriverCode = hiredetails.DriverCode,
                DepartureDate = DateTime.Now.Date,
                UserLocationId = hiredetails.UserLocationId,
                VehicleTripRegistrationId = vehTripRegId,
                DepartureTerminalId = hiredetails.DepartureTerminalId
            };

            _repo.Insert(hire);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateHire(HireBusDTO hiredDetails)
        {
            var hire = await _repo.GetAsync(hiredDetails.Id);

            if (hire == null)
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.NULL_ENTRY_REJECTED);

            hire.DriverCode = hiredDetails.DriverCode;
            hire.DestinationAddress = hiredDetails.DestinationAddress;
            hire.DepartureAddress = hiredDetails.DepartureAddress;
            hire.Amount = hiredDetails.Amount;
            hire.DepartureTerminalId = hiredDetails.DepartureTerminalId;
            hire.ArrivalDate = hiredDetails.ArrivalDate;
            hire.ReceivedLocationId = hiredDetails.ReceivedLocationId;
            _repo.Update(hire);

            await _unitOfWork.SaveChangesAsync();
        }

        public Task<List<HireBusDTO>> GetHireDetailsByTerminalId(int terminalId)
        {
            var hiredbuses = from hire in _repo.GetAll()
                             join vehicle in _vhlRepo.GetAll()
                             on hire.VehicleId equals vehicle.Id
                             join driver in _drvRepo.GetAll()
                             on hire.DriverCode equals driver.Code
                             join terminal in _trvRepo.GetAll()
                             on hire.UserLocationId equals terminal.Id
                             where hire.UserLocationId == terminalId
                             && hire.DepartureDate == DateTime.Now.Date
                             select new HireBusDTO
                             {
                                 Id = hire.Id,
                                 DestinationAddress = hire.DestinationAddress,
                                 DepartureAddress = hire.DepartureAddress,
                                 DepartureDate = hire.DepartureDate,
                                 DriverCode = hire.DriverCode,
                                 DriverName = driver.Name,
                                 LocationName = terminal.Name,
                                 RegistrationNo = vehicle.RegistrationNumber,
                                 DepartureTerminalId = hire.DepartureTerminalId,
                                 IsManifestPrinted = hire.IsManifestPrinted
                             };

            var data = hiredbuses.ToListAsync();
            return data;
        }
    }
}
