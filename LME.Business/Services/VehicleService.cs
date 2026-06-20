using IPagedList;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using LME.Core.Exceptions;
using LME.Core.Utils;
using LME.Data.efCore.Context;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using LME.Data.Utils.Extensions;
using LME.Messaging.Sms;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LME.Business.Services
{
    public interface IVehicleService
    {
        Task AddVehicle(VehicleDTO vehicle);
        Task<IPagedList<VehicleDTO>> GetVehicles(int pageNumber, int pageSize, string searchTerm);
        Task<VehicleDTO> GetVehicleById(int vehicleId);
        Task<bool> UpdateVehicleAssignments(int vehicleId, VehicleAssignmentDTO model);
        Task<List<VehicleDTO>> GetAvailableVehicles();
        Task<List<VehicleDTO>> GetAvailableVehiclesByTerminal(int terminalId);
        Task<VehicleDTO> GetVehiclesByRegNum(string regNum);
        Task RemoveVehicle(int vehicleId);
        Task UpdateVehicle(int id, VehicleDTO vehicle);
        Task<List<VehicleDTO>> GetAvailableVehiclesInTerminal();

        Task<List<VehicleDTO>> GetVehiclesByTerminalHeader(int LocationId);
        Task<IPagedList<VehicleDTO>> GetVehiclesByTerminalHeaderb(int LocationId);
        Task<IPagedList<TerminalDTO>> GetTerminalHeader(int pageNumber, int pageSize, string searchTerm);
        Task<List<VehicleDTO>> GetVehicleslist();
        Task<bool> AllocateBuses(VehicleAllocationDTO queryDto);
        Task<VehicleDTO> GetVehicleByIdWithDriverName(int id);
        Task<List<VehicleDTO>> VehiclesRemainingInTerminal(int terminalId);

        bool AllocateVehicleConfirmation(int vehicleId);
        Task<bool> DeleteFromVehicleAllocationTable(int? terminalId);
        Task<IPagedList<VehicleDTO>> VehicleByStatus(int pageNumber, int pageSize, string searchTerm, DateModel search);
        Task<List<VehicleDTO>> GetVehiclesInWorkshop();
        bool UpdateVehicleStatus(int vehiclestatusinputid, VehicleStatus? status);
    }

    public class VehicleService : IVehicleService
    {
        private readonly IRepository<Vehicle> _vehicleRepo;
        private readonly IRepository<VehicleTripRegistration, Guid> _vhclTrip;
        private readonly IDriverService _driversvc;
        private readonly IRepository<VehiclePart> _vehiclepartRepo;
        private readonly IRepository<VehicleModel> _vehicleModelRepo;
        private readonly IRepository<Terminal> _terminalRepo;
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceHelper _serviceHelper;
        private readonly IRepository<State> _stateRepo;
        private readonly IFranchizeService _franchizeService;
        private readonly ISMSService _smsSvc;
        private readonly IUserService _userSvc;
        private readonly IRepository<Manifest, Guid> _manifestRepo;
        private readonly IRepository<VehicleAllocationDetailModel> _vehicleAlloRepo;
        private readonly IEmployeeService _employeeSvc;
        private readonly IRepository<VehicleAllocationDetailModel> _vehAllocDet;

        public VehicleService(IRepository<Vehicle> vehicleRepo, IDriverService driversvc, IRepository<VehicleAllocationDetailModel> vehicleAlloRepo, IFranchizeService franchizeService,
            IRepository<VehiclePart> vehiclepartRepo, IRepository<VehicleModel> vehicleModelRepo,
            IRepository<Terminal> terminalRepo, IRepository<Employee> employeeRepo,
            IUnitOfWork unitOfWork, IServiceHelper serviceHelper, IRepository<State> stateRepo, ISMSService smsSvc, IRepository<Manifest, Guid> manifestRepo,
            IRepository<VehicleTripRegistration, Guid> vhclTrip, IUserService userSvc, IEmployeeService employeeSvc,
            IRepository<VehicleAllocationDetailModel> vehAllocDet)
        {
            _vehicleRepo = vehicleRepo;
            _driversvc = driversvc;
            _vehiclepartRepo = vehiclepartRepo;
            _vehicleModelRepo = vehicleModelRepo;
            _terminalRepo = terminalRepo;
            _employeeRepo = employeeRepo;
            _unitOfWork = unitOfWork;
            _serviceHelper = serviceHelper;
            _stateRepo = stateRepo;
            _franchizeService = franchizeService;
            _smsSvc = smsSvc;
            _manifestRepo = manifestRepo;
            _vhclTrip = vhclTrip;
            _employeeSvc = employeeSvc;
            _vehicleAlloRepo = vehicleAlloRepo;
            _userSvc = userSvc;
            _vehAllocDet = vehAllocDet;
        }

        private IQueryable<VehicleDTO> _QueryVehicles()
        {
            var vehicles =
                                from vehicle in _vehicleRepo.GetAll()

                                join vehiclemodel in _vehicleModelRepo.GetAll() on vehicle.VehicleModelId equals vehiclemodel.Id

                                join vehicleLocation in _terminalRepo.GetAll() on vehicle.LocationId equals vehicleLocation.Id
                                into vehilceLocations
                                from vehilceLocation in vehilceLocations.DefaultIfEmpty()


                                join driver in _driversvc.GetAll() on vehicle.DriverId equals driver.Id
                                into drivers
                                from driver in drivers.DefaultIfEmpty()

                                join franchise in _franchizeService.GetAll() on vehicle.FranchizeId equals franchise.Id
                                into franchises
                                from franchise in franchises.DefaultIfEmpty()

                                orderby vehicle.CreationTime descending
                                select new VehicleDTO
                                {
                                    Details = vehicle.RegistrationNumber + " ( " + vehicle.Status.ToString() + (vehicle.Status == VehicleStatus.Working ? " " : " IN " + vehilceLocation.Name) + " )",
                                    Id = vehicle.Id,
                                    RegistrationNumber = vehicle.RegistrationNumber,
                                    ChasisNumber = vehicle.ChasisNumber,
                                    EngineNumber = vehicle.EngineNumber,
                                    IMEINumber = vehicle.IMEINumber,
                                    Type = vehicle.Type,
                                    VehicleStatus = vehicle.Status,
                                    DateCreated = vehicle.CreationTime,
                                    LocationId = vehilceLocation.Id,
                                    LocationName = vehilceLocation.Name,
                                    VehicleModelId = vehiclemodel.Id,
                                    VehicleModelName = vehiclemodel.Name,
                                    IsOperational = vehicle.IsOperational,
                                    //DriverId = driver.Id,
                                    //DriverName = driver.Name,                   
                                    FranchizeId = franchise.Id,
                                    FranchiseName = franchise.FirstName,
                                    Description = vehicle.Description,
                                    LicenseDate = vehicle.LicenseDate,
                                    LicenseExpiration = vehicle.LicenseExpiration,
                                    InsuranceDate = vehicle.InsuranceDate,
                                    InsuranceExpiration = vehicle.InsuranceExpiration,
                                    RoadWorthinessDate = vehicle.RoadWorthinessDate,
                                    RoadWorthinessExpiration = vehicle.RoadWorthinessExpiration
                                };
            return vehicles;
        }

        public Task<IPagedList<VehicleDTO>> GetVehicles(int pageNumber, int pageSize, string searchTerm)
        {
            var vehicles = _QueryVehicles();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                vehicles = vehicles.Where(
                                v => v.RegistrationNumber.Contains(searchTerm)
                                || v.Type.Contains(searchTerm)
                                || v.EngineNumber.Contains(searchTerm)
                                || v.ChasisNumber.Contains(searchTerm)
                                || v.LocationName.Contains(searchTerm));
            }

            return vehicles.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
        }

        private async Task<bool> IsValidVehicleModel(int vehicleModelId)
        {
            return vehicleModelId > 0 &&
            await _vehicleModelRepo.ExistAsync(m => m.Id == vehicleModelId);
        }

        private async Task<bool> IsValidDriver(int driverId)
        {
            return driverId > 0 &&
            await _driversvc.ExistAsync(m => m.Id == driverId);
        }

        public async Task AddVehicle(VehicleDTO vehicleDto)
        {

            if (!await IsValidVehicleModel(vehicleDto.VehicleModelId))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VEHICLE_MODEL_NOT_EXIST);
            }

            if (vehicleDto.DriverId != null && !await IsValidDriver(vehicleDto.DriverId.Value))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);
            }

            // new vehicles are operational
            vehicleDto.IsOperational = true;

            vehicleDto.RegistrationNumber = vehicleDto.RegistrationNumber.Trim();

            var vehicleRegNumber = vehicleDto.RegistrationNumber.ToLower();

            if (await _vehicleRepo.ExistAsync(v => v.RegistrationNumber.ToLower() == vehicleRegNumber))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VEHICLE_EXIST);
            }

            var vehicle = new Vehicle
            {
                RegistrationNumber = vehicleDto.RegistrationNumber,
                ChasisNumber = vehicleDto.ChasisNumber,
                EngineNumber = vehicleDto.EngineNumber,
                IMEINumber = vehicleDto.IMEINumber,
                Type = vehicleDto.Type,
                Status = vehicleDto.VehicleStatus,
                VehicleModelId = vehicleDto.VehicleModelId,
                LocationId = vehicleDto.LocationId,
                IsOperational = vehicleDto.IsOperational,
                DriverId = vehicleDto.DriverId,
                FranchizeId = vehicleDto.FranchizeId,
                LicenseDate = vehicleDto.LicenseDate,
                InsuranceDate = vehicleDto.InsuranceDate,
                Description = vehicleDto.Description,
                LicenseExpiration = vehicleDto.LicenseExpiration,
                InsuranceExpiration = vehicleDto.InsuranceExpiration,
                RoadWorthinessDate = vehicleDto.RoadWorthinessDate,
                RoadWorthinessExpiration = vehicleDto.RoadWorthinessExpiration
            };

            _vehicleRepo.Insert(vehicle);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<VehicleDTO> GetVehicleById(int id)
        {
            var vehicle = await _vehicleRepo.GetAsync(id);

            if (vehicle == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VEHICLE_EXIST);
            }

            return new VehicleDTO
            {
                Id = vehicle.Id,
                RegistrationNumber = vehicle.RegistrationNumber,
                ChasisNumber = vehicle.ChasisNumber,
                EngineNumber = vehicle.EngineNumber,
                IMEINumber = vehicle.IMEINumber,
                Type = vehicle.Type,
                VehicleStatus = vehicle.Status,
                DateCreated = vehicle.CreationTime,
                IsOperational = vehicle.IsOperational,
                DriverId = vehicle.DriverId,
                VehicleModelId = vehicle.VehicleModelId,
                LocationId = vehicle.LocationId,
                FranchizeId = vehicle.FranchizeId,
                LicenseDate = vehicle.LicenseDate,
                InsuranceDate = vehicle.InsuranceDate,
                LicenseExpiration = vehicle.LicenseExpiration,
                InsuranceExpiration = vehicle.InsuranceExpiration,
                RoadWorthinessDate = vehicle.RoadWorthinessDate,
                RoadWorthinessExpiration = vehicle.RoadWorthinessExpiration
            };
        }

        public Task<VehicleDTO> GetVehicleByIdWithDriverName(int id)
        {
            var vehicles = from vehicle in _vehicleRepo.GetAll()
                           join driver in _driversvc.GetAll() on vehicle.DriverId equals driver.Id
                           where vehicle.Id == id

                           select new VehicleDTO
                           {
                               Id = vehicle.Id,
                               RegistrationNumber = vehicle.RegistrationNumber,
                               ChasisNumber = vehicle.ChasisNumber,
                               EngineNumber = vehicle.EngineNumber,
                               IMEINumber = vehicle.IMEINumber,
                               Type = vehicle.Type,
                               VehicleStatus = vehicle.Status,
                               DateCreated = vehicle.CreationTime,
                               IsOperational = vehicle.IsOperational,
                               DriverId = vehicle.DriverId,
                               VehicleModelId = vehicle.VehicleModelId,
                               LocationId = vehicle.LocationId,
                               FranchizeId = vehicle.FranchizeId,
                               DriverName = driver.Name,
                               DriverCode = driver.Code,
                               LicenseDate = vehicle.LicenseDate,
                               InsuranceDate = vehicle.InsuranceDate,
                               LicenseExpiration = vehicle.LicenseExpiration,
                               InsuranceExpiration = vehicle.InsuranceExpiration,
                               RoadWorthinessDate = vehicle.RoadWorthinessDate,
                               RoadWorthinessExpiration = vehicle.RoadWorthinessExpiration
                           };

            return vehicles.AsNoTracking().FirstOrDefaultAsync();

        }


        public async Task<bool> UpdateVehicleAssignments(int id, VehicleAssignmentDTO model)
        {
            if (model is null)
                return false;

            var vehicle = await _vehicleRepo.GetAsync(id);

            if (vehicle == null)
                return false;

            var driver = (await _driversvc.FirstOrDefaultAsync(c => c.Code == model.PryDriver));


            if (driver == null)
            {
                throw new LMEGenericException($"Driver ({model.PryDriver}) not found");
            }

            Driver handOverDriver = null;

            if (!string.IsNullOrEmpty(model.NewHandOverDriverCode))
            {
                handOverDriver = (await _driversvc.FirstOrDefaultAsync(c => c.Code == model.NewHandOverDriverCode));
                if (handOverDriver == null)
                {
                    throw new LMEGenericException($"Hand over driver ({model.NewHandOverDriverCode}) not found");
                }
            }

            // Set primary captain  vehicle/ but first take away current captain from this vehicle
            if (driver.VehicleRegistrationNumber != vehicle.RegistrationNumber)
            {
                var currAssignedCaptains = await _driversvc.GetDriverByBusNumberAsync(vehicle.RegistrationNumber);

                if (currAssignedCaptains != null && currAssignedCaptains.Code != model.PryDriver)
                {
                    var curPry = await _driversvc.GetAsync(currAssignedCaptains.Id);
                    if (curPry == null)
                        throw new LMEGenericException($"Unable to load previous owner of vehicle({vehicle.RegistrationNumber}) for deassignement");

                    curPry.VehicleRegistrationNumber = "";
                }
            }

            driver.VehicleRegistrationNumber = vehicle.RegistrationNumber;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public Task<List<VehicleDTO>> GetAvailableVehicles()
        {
            var vehicles =
               from vehicle in _vehicleRepo.GetAll()

               join vehiclemodel in _vehicleModelRepo.GetAll() on vehicle.VehicleModelId equals vehiclemodel.Id

               join vehicleLocation in _terminalRepo.GetAll() on vehicle.LocationId equals vehicleLocation.Id
               into vehilceLocations
               from vehilceLocation in vehilceLocations.DefaultIfEmpty()

               where vehicle.Status == VehicleStatus.Idle
               select new VehicleDTO
               {
                   Details = vehicle.RegistrationNumber + " ( " + vehicle.Status.ToString() + (vehicle.Status == VehicleStatus.Working ? " " : " IN " + vehilceLocation.Name) + " )",
                   Id = vehicle.Id,
                   RegistrationNumber = vehicle.RegistrationNumber,
                   ChasisNumber = vehicle.ChasisNumber,
                   EngineNumber = vehicle.EngineNumber,
                   IMEINumber = vehicle.IMEINumber,
                   Type = vehicle.Type,
                   LocationId = vehilceLocation.Id,
                   LocationName = vehilceLocation.Name,
                   VehicleModelId = vehiclemodel.Id,
                   VehicleModelName = vehiclemodel.Name,
                   IsOperational = vehicle.IsOperational
               };

            return vehicles.AsNoTracking().ToListAsync();
        }


        public Task<List<VehicleDTO>> GetAvailableVehiclesByTerminal(int terminalId)
        {
            var vehicles =
                from vehicle in _vehicleRepo.GetAll()
                join driver in _driversvc.GetAll() on vehicle.DriverId equals driver.Id into drives
                from drv in drives.DefaultIfEmpty()
                join vehiclemodel in _vehicleModelRepo.GetAll() on vehicle.VehicleModelId equals vehiclemodel.Id

                join vehicleLocation in _terminalRepo.GetAll() on vehicle.LocationId equals vehicleLocation.Id
                into vehilceLocations
                from vehilceLocation in vehilceLocations.DefaultIfEmpty()


                where vehicle.LocationId == terminalId
                //&& (vehicle.Status == VehicleStatus.Idle || vehicle.Status == VehicleStatus.InTransit)
                select new VehicleDTO
                {
                    Details = vehicle.RegistrationNumber + " ( " + vehicle.Status + (vehicle.Status == VehicleStatus.Working ? " " : " IN " + vehilceLocation.Name) + " )",
                    Id = vehicle.Id,
                    RegistrationNumber = vehicle.RegistrationNumber,
                    ChasisNumber = vehicle.ChasisNumber,
                    EngineNumber = vehicle.EngineNumber,
                    IMEINumber = vehicle.IMEINumber,
                    Type = vehicle.Type,
                    LocationId = vehilceLocation.Id,
                    LocationName = vehilceLocation.Name,
                    VehicleModelId = vehiclemodel.Id,
                    VehicleModelName = vehiclemodel.Name,
                    IsOperational = vehicle.IsOperational,
                    VehicleStatus = vehicle.Status,
                    DriverName = drv.Name != null ? drv.Name : "Not Available",
                    DriverNo = drv.Phone1 != null ? drv.Phone1 : "Not Available"
                };

            return vehicles.AsNoTracking().ToListAsync();
        }


        public Task<List<VehicleDTO>> GetAvailableVehiclesInTerminal(int terminalId)
        {
            var vehicles =
                from vehicle in _vehicleRepo.GetAll()

                join driver in _driversvc.GetAll() on vehicle.RegistrationNumber equals driver.VehicleRegistrationNumber
                into drivers
                from driver in drivers.DefaultIfEmpty()

                join vehiclemodel in _vehicleModelRepo.GetAll() on vehicle.VehicleModelId equals vehiclemodel.Id

                join vehicleLocation in _terminalRepo.GetAll() on vehicle.LocationId equals vehicleLocation.Id
               into vehilceLocations

                from vehilceLocation in vehilceLocations.DefaultIfEmpty()

                where vehicle.LocationId == terminalId && (vehicle.Status == VehicleStatus.Idle || vehicle.Status == VehicleStatus.TerminalUse)
                select new VehicleDTO
                {
                    Details = vehicle.RegistrationNumber + " ( " + vehicle.Status.ToString() + (vehicle.Status == VehicleStatus.Working ? " " : " IN " + vehilceLocation.Name) + " )",
                    Id = vehicle.Id,
                    RegistrationNumber = vehicle.RegistrationNumber,
                    ChasisNumber = vehicle.ChasisNumber,
                    EngineNumber = vehicle.EngineNumber,
                    IMEINumber = vehicle.IMEINumber,
                    Type = vehicle.Type,
                    LocationId = vehilceLocation.Id,
                    LocationName = vehilceLocation.Name,
                    VehicleModelId = vehiclemodel.Id,
                    VehicleModelName = vehiclemodel.Name,
                    IsOperational = vehicle.IsOperational,
                    DriverName = driver.Name,
                    DriverCode = driver.Code
                };

            return vehicles.AsNoTracking().ToListAsync();
        }


        public Task<VehicleDTO> GetVehiclesByRegNum(string regNum)
        {
            var vehicles =
                 from vehicle in _vehicleRepo.GetAll()
                 join vehicleLocation in _terminalRepo.GetAll() on vehicle.LocationId equals vehicleLocation.Id

            into vehilceLocations
                 from vehilceLocation in vehilceLocations.DefaultIfEmpty()
                 where vehicle.RegistrationNumber == regNum

                 select new VehicleDTO
                 {
                     Details = vehicle.RegistrationNumber + " ( " + vehicle.Status + (vehicle.Status == VehicleStatus.Working ? " " : " IN " + vehilceLocation.Name) + " )",
                     Id = vehicle.Id,
                     RegistrationNumber = vehicle.RegistrationNumber,
                     VehicleModelId = vehicle.VehicleModelId,
                     IMEINumber = vehicle.IMEINumber,
                     Type = vehicle.Type,
                     LocationId = vehilceLocation.Id,
                     LocationName = vehilceLocation.Name,
                     DateCreated = vehicle.CreationTime,
                     VehicleStatus = vehicle.Status,
                     IsOperational = vehicle.IsOperational,
                 };

            return vehicles.AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task RemoveVehicle(int vehicleId)
        {
            var vehicle = await _vehicleRepo.GetAsync(vehicleId);

            if (vehicle == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VEHICLE_NOT_EXIST);
            }

            _vehicleRepo.Delete(vehicle);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateVehicle(int id, VehicleDTO vehicleDto)
        {
            var vehicle = await _vehicleRepo.GetAsync(id);

            if (vehicle == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VEHICLE_NOT_EXIST);
            }

            if (vehicleDto.DriverId != null && !await IsValidDriver(vehicleDto.DriverId.Value))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);
            }

            vehicle.EngineNumber = vehicleDto.EngineNumber;
            vehicle.RegistrationNumber = vehicleDto.RegistrationNumber.Trim();
            vehicle.ChasisNumber = vehicleDto.ChasisNumber;
            vehicle.VehicleModelId = vehicleDto.VehicleModelId;
            vehicle.Type = vehicleDto.Type;
            vehicle.Status = vehicleDto.VehicleStatus;
            vehicle.DriverId = vehicleDto.DriverId;
            //vehicle.Driver.Name = vehicleDto.DriverName;
            vehicle.LocationId = vehicleDto.LocationId;
            vehicle.FranchizeId = vehicleDto.FranchizeId;
            vehicle.LicenseDate = vehicleDto.LicenseDate;
            vehicle.InsuranceDate = vehicleDto.InsuranceDate;
            vehicle.Description = vehicleDto.Description;
            vehicle.LicenseExpiration = vehicleDto.LicenseExpiration;
            vehicle.InsuranceExpiration = vehicleDto.InsuranceExpiration;
            vehicle.RoadWorthinessDate = vehicleDto.RoadWorthinessDate;
            vehicle.RoadWorthinessExpiration = vehicleDto.RoadWorthinessExpiration;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<VehicleDTO>> GetAvailableVehiclesInTerminal()
        {
            var employeeTerminal = await (from employee in _employeeRepo.GetAllIncluding(x => x.User)
                                          join terminal in _terminalRepo.GetAll() on employee.TerminalId equals terminal.Id
                                          where employee.User.UserName == _serviceHelper.GetCurrentUserEmail()
                                          select terminal).FirstOrDefaultAsync();

            return employeeTerminal is null ? new List<VehicleDTO>() :
                await GetAvailableVehiclesInTerminal(employeeTerminal.Id);
        }


        // Create Header/Detail for vehicle allocation
        public Task<List<VehicleDTO>> GetVehiclesByTerminalHeader(int LocationId)
        {
            var vehicles = from vehicle in _vehicleRepo.GetAll()
                           where (vehicle.LocationId == LocationId)
                           orderby vehicle.CreationTime descending

                           select new VehicleDTO
                           {
                               Id = vehicle.Id,
                               RegistrationNumber = vehicle.RegistrationNumber,
                               ChasisNumber = vehicle.ChasisNumber,
                               EngineNumber = vehicle.EngineNumber,
                               IMEINumber = vehicle.IMEINumber,
                               Type = vehicle.Type,
                               VehicleStatus = vehicle.Status,
                               DateCreated = vehicle.CreationTime,
                               IsOperational = vehicle.IsOperational,
                               DriverId = vehicle.DriverId,
                               VehicleModelId = vehicle.VehicleModelId,
                               LocationId = vehicle.LocationId,

                           };

            return vehicles.AsNoTracking().ToListAsync();

        }

        Task<IPagedList<TerminalDTO>> IVehicleService.GetTerminalHeader(int pageNumber, int pageSize, string searchTerm)
        {
            var terminals =
               from terminal in _terminalRepo.GetAll()
               join state in _stateRepo.GetAll() on terminal.StateId equals state.Id
               where (terminal.TerminalType == TerminalType.Physical && string.IsNullOrWhiteSpace(searchTerm) || terminal.Name.Contains(searchTerm))

               orderby terminal.CreationTime descending
               select new TerminalDTO
               {
                   Id = terminal.Id,
                   Name = state.Name + " (" + terminal.Name + ")",
                   Code = terminal.Code,
                   Image = terminal.Image,
                   Latitude = terminal.Latitude,
                   Longitude = terminal.Longitude,
                   StateId = state.Id,
                   StateName = state.Name,
                   BookingType = BookingTypes.Terminal,
                   StartDate = terminal.TerminalStartDate,
                   IsNew = terminal.IsNew,
                   TerminalType = terminal.TerminalType,
                   ContactPerson = terminal.ContactPerson,
                   ContactPersonNo = terminal.ContactPersonNo,
                   Address = terminal.Address,

               };

            return terminals.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
        }

        public Task<List<VehicleDTO>> GetVehicleslist()
        {
            var vehicles = from vehicle in _vehicleRepo.GetAll()
                           where (vehicle.Status != VehicleStatus.Accidented)
                           where (vehicle.Status != VehicleStatus.InWorkshop)
                           where (vehicle.Status != VehicleStatus.BrokenDown)

                           orderby vehicle.CreationTime descending

                           select new VehicleDTO
                           {
                               Id = vehicle.Id,
                               RegistrationNumber = vehicle.RegistrationNumber,
                               ChasisNumber = vehicle.ChasisNumber,
                               EngineNumber = vehicle.EngineNumber,
                               IMEINumber = vehicle.IMEINumber,
                               Type = vehicle.Type,
                               VehicleStatus = vehicle.Status,
                               DateCreated = vehicle.CreationTime,
                               IsOperational = vehicle.IsOperational,
                               DriverId = vehicle.DriverId,
                               VehicleModelId = vehicle.VehicleModelId,
                               LocationId = vehicle.LocationId,
                               LicenseDate = vehicle.LicenseDate,
                               InsuranceDate = vehicle.InsuranceDate,
                               LicenseExpiration = vehicle.LicenseExpiration,
                               InsuranceExpiration = vehicle.InsuranceExpiration,
                               RoadWorthinessDate = vehicle.RoadWorthinessDate,
                               RoadWorthinessExpiration = vehicle.RoadWorthinessExpiration
                           };

            return vehicles.AsNoTracking().ToListAsync();
        }

        //getting list of vechicle per terminal
        public Task<IPagedList<VehicleDTO>> GetVehiclesByTerminalHeaderb(int LocationId)
        {
            var vehicles = from vehicle in _vehicleRepo.GetAll()
                           join driver in _driversvc.GetAll() on vehicle.DriverId equals driver.Id into drives
                           from drv in drives.DefaultIfEmpty()
                           where (vehicle.LocationId == LocationId
                           //&& vehicle.Status == VehicleStatus.Idle
                           )
                           orderby vehicle.CreationTime descending

                           select new VehicleDTO
                           {
                               Id = vehicle.Id,
                               RegistrationNumber = vehicle.RegistrationNumber,
                               ChasisNumber = vehicle.ChasisNumber,
                               EngineNumber = vehicle.EngineNumber,
                               IMEINumber = vehicle.IMEINumber,
                               Type = vehicle.Type,
                               VehicleStatus = vehicle.Status,
                               DateCreated = vehicle.CreationTime,
                               IsOperational = vehicle.IsOperational,
                               DriverId = vehicle.DriverId,
                               VehicleModelId = vehicle.VehicleModelId,
                               LocationId = vehicle.LocationId,
                               DriverName = drv.Name != null ? drv.Name : "Not Available"
                           };

            return vehicles.AsNoTracking().ToPagedListAsync(1, int.MaxValue);
        }

        public async Task<bool> AllocateBuses(VehicleAllocationDTO queryDto)
        {
            if (!string.IsNullOrEmpty(queryDto.Type.ToString()) && queryDto.Type.ToString() != "0")
            {
                await SendAllocateMessage(queryDto);
            }
            else
            {
                string AllRegs = queryDto.RegistrationNumber;
                string[] AllRegsvalues = AllRegs.Split(',');
                dynamic test = AllRegsvalues;
                foreach (var item in AllRegsvalues)
                {
                    if (item == "")
                    {
                        continue;
                    }
                    else if (item != null)
                    {
                        int id = Convert.ToInt32(item.ToString());
                        var vehicle = await _vehicleRepo.GetAsync(id);
                        vehicle.VehicleModel = await _vehicleModelRepo.GetAsync(vehicle.VehicleModelId);
                        var email = await _userSvc.FindByNameAsync(_serviceHelper.GetCurrentUserEmail());
                        queryDto.Email = email.Email;
                        vehicle.LocationId = queryDto.LocationId;
                        vehicle.Status = VehicleStatus.Idle; //new

                        var check = _vehicleAlloRepo.GetAll().Where(s => s.VehicleId == vehicle.Id && s.TransactionDate.Date == DateTime.UtcNow.Date);

                        if (check.Count() != 0)
                        {
                            check.FirstOrDefault().TransactionDate = DateTime.Now;
                            check.FirstOrDefault().DestinationTerminal = vehicle.LocationId;

                            await _unitOfWork.SaveChangesAsync();
                        }

                        else if (check.Count() == 0)
                        {
                            _vehicleAlloRepo.Insert(new VehicleAllocationDetailModel
                            {
                                VehicleId = vehicle.Id,
                                DriverId = vehicle.DriverId,
                                VehicleName = vehicle.VehicleModel.Name,
                                DestinationTerminal = vehicle.LocationId,
                                UserEmail = queryDto.Email,
                                TransactionDate = DateTime.Now,
                                CreatorUserId = _serviceHelper.GetCurrentUserId(),

                            });
                        }

                        await _unitOfWork.SaveChangesAsync();
                    };
                }
            }
            return true;
        }


        public async Task<bool> SendAllocateMessage(VehicleAllocationDTO queryDto)
        {
            string ComposedDetail = "";
            string joined = "";
            string DRegNumber = "";
            string NewL = HttpUtility.HtmlEncode("<br />");

            IQueryable<VehicleAllocationDTO> Terminal = null;
            // Reset All assigned Vehicle location to Default
            if (queryDto.Type == 3)
            {
                var vehicleinfo = from vvehicle in _vehicleRepo.GetAll()
                                  .Where(x => x.Status != VehicleStatus.Accidented)
                                  .Where(x => x.Status != VehicleStatus.InWorkshop)
                                  .Where(x => x.Status != VehicleStatus.BrokenDown)
                                  select new VehicleAllocationDTO
                                  {
                                      RegistrationNumber = vvehicle.RegistrationNumber,
                                      LocationId = vvehicle.LocationId,
                                      DriverId = vvehicle.DriverId,
                                      Id = vvehicle.Id
                                  };
                foreach (var detail in vehicleinfo)
                {
                    int id = Convert.ToInt32("68");
                    var vehicle = await _vehicleRepo.GetAsync(detail.Id);
                    vehicle.LocationId = id;
                    vehicle.Status = VehicleStatus.Idle;
                    await _unitOfWork.SaveChangesAsync();
                }
            }
            else if (queryDto.Type == 4)
            {
                var vehicl = from veh in _vehicleRepo.GetAll()
                             .Where(x => x.LocationId == queryDto.LocationId)
                             .Where(x => x.Status != VehicleStatus.Accidented)
                             .Where(x => x.Status != VehicleStatus.InWorkshop)
                             .Where(x => x.Status != VehicleStatus.BrokenDown)
                             select new VehicleAllocationDTO
                             {
                                 RegistrationNumber = veh.RegistrationNumber,
                                 LocationId = veh.LocationId,
                                 DriverId = veh.DriverId,
                                 Id = veh.Id
                             };
                foreach (var details in vehicl)
                {
                    int id = Convert.ToInt32("68");
                    var vehicle = await _vehicleRepo.GetAsync(details.Id);
                    vehicle.LocationId = id;
                    vehicle.Status = VehicleStatus.Idle;
                    await _unitOfWork.SaveChangesAsync();
                }

            }
            //multiple terminal reset
            else if (queryDto.Type == 5)
            {
                string All = queryDto.Terminals;
                string[] AllTerms = All.Split(',');
                dynamic test = AllTerms;
                foreach (var item in AllTerms)
                {
                    if (item == "")
                    {
                        continue;
                    }
                    else if (item != null)
                    {
                        var termina = from term in _terminalRepo.GetAll()
                                      .Where(x => x.Id.ToString() == item)
                                      select new TerminalDTO
                                      {
                                          Id = term.Id,
                                          Name = term.Name
                                      };

                        foreach (var terms in termina)
                        {
                            var vehicl = from veh in _vehicleRepo.GetAll()
                             .Where(x => x.LocationId == terms.Id)
                             .Where(x => x.Status != VehicleStatus.Accidented)
                             .Where(x => x.Status != VehicleStatus.InWorkshop)
                             .Where(x => x.Status != VehicleStatus.BrokenDown)
                                         select new VehicleAllocationDTO
                                         {
                                             RegistrationNumber = veh.RegistrationNumber,
                                             LocationId = veh.LocationId,
                                             DriverId = veh.DriverId,
                                             Id = veh.Id
                                         };
                            foreach (var details in vehicl)
                            {
                                int id = Convert.ToInt32("68");
                                var vehicle = await _vehicleRepo.GetAsync(details.Id);
                                vehicle.LocationId = id;
                                vehicle.Status = VehicleStatus.Idle;
                                await _unitOfWork.SaveChangesAsync();
                            }
                        }
                    }
                }
            }
            else
            {
                //send sms to a specified terminal after assigning of vehicles
                if (queryDto.Type == 2)
                {
                    Terminal = from terminal in _terminalRepo.GetAll().Where(x => x.Id == queryDto.LocationId)
                               select new VehicleAllocationDTO
                               {
                                   TerminalId = terminal.Id,
                                   ContactPersonNo = terminal.ContactPersonNo,
                                   TerminalName = terminal.Name
                               };
                }
                //send sms to all terminals after assigning of vehicles
                else if (queryDto.Type == 1)
                {   //var newInClause = new string[] { "26", "16", "30" }.Where(x => x.LocationId == 26 || x.LocationId == 16 || x.LocationId == 30 );
                    Terminal = from terminal in _terminalRepo.GetAll().Where(x => x.TerminalType == TerminalType.Physical)
                               select new VehicleAllocationDTO
                               {
                                   TerminalId = terminal.Id,
                                   ContactPersonNo = terminal.ContactPersonNo,
                                   TerminalName = terminal.Name
                               };
                }
                foreach (var item in Terminal)
                {
                    if (!string.IsNullOrEmpty(item.ContactPersonNo))
                    {
                        var vehicleinfo = from vehicle in _vehicleRepo.GetAll()
                                              //join driverinfo  in _driversvc.GetAll() on vehicle.DriverId equals driverinfo.Id
                                          where (vehicle.LocationId == item.TerminalId)
                                          select new VehicleAllocationDTO
                                          {
                                              RegistrationNumber = vehicle.RegistrationNumber,
                                              //Details = vehicle.RegistrationNumber + " - " + driverinfo.Name,
                                              DriverId = vehicle.DriverId

                                          };

                        StringBuilder AllDetails = new StringBuilder();
                        foreach (var detail in vehicleinfo)
                        {
                            DRegNumber = detail.RegistrationNumber.ToString();
                            var Dname = await _driversvc.GetDriverById(detail.DriverId);
                            string ShortDname = "";
                            if (detail.DriverId == 497)
                            {
                                ShortDname = "N/A";
                            }
                            else
                            {
                                if (Dname == null)
                                {
                                    ShortDname = "NOTA";
                                }
                                else
                                {
                                    ShortDname = Dname.Name as string;
                                }

                            }
                            ComposedDetail = "  " + DRegNumber + " - " + ShortDname;
                            AllDetails.Append(string.Format("{0};", ComposedDetail));
                            AllDetails.Append("\r\n").Replace(System.Environment.NewLine, "\r\n");
                            //joined = string.Join(",", ComposedDetail);
                        }
                        string smsMessageb = $"Vehicles allocated are \r\n" + AllDetails.ToString();
                        await SendSMS(item.ContactPersonNo, smsMessageb);

                    }
                }
            }

            return true;
        }

        private async Task SendSMS(string phoneNumber, string smsMessageb)
        {
            string smsMessage = smsMessageb;
            try
            {
                await Task.Factory.StartNew(() => _smsSvc.SendSMSNow(smsMessage, recipient: phoneNumber.ToNigeriaMobile()));
            }

            catch (Exception)
            {
            }
        }

        public async Task<List<VehicleDTO>> VehiclesRemainingInTerminal(int terminalId)
        {
            var AllocDate = DateTime.Now.Date.AddDays(-1);
            var EAllocdate = AllocDate.AddHours(23);
            var travelDate = DateTime.Now.Date;
            var etravelDate = DateTime.Now;

            var reports = await _unitOfWork
                .GetDbContext<ApplicationDbContext>()
                .Database.ExecuteSqlToObject<VehicleDTO>(@"Exec sp_LeftOver",
                                                                AllocDate, EAllocdate, travelDate, etravelDate, terminalId);
            return reports.ToList();

        }
        public bool AllocateVehicleConfirmation(int vehicleId)
        {
            var exists = from confirm in _vehicleAlloRepo.GetAll()
                         where confirm.VehicleId == vehicleId && confirm.TransactionDate.Date == DateTime.UtcNow.Date

                         select confirm;

            return exists.FirstOrDefault() != null ? true : false;
        }

        public async Task<bool> DeleteFromVehicleAllocationTable(int? terminalId)
        {
            DateTime startDate = DateTime.UtcNow.Date;

            DateTime endDate = DateTime.Now;

            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<bool>(@"Exec spDeleteFromVehicleAllocationTable", startDate, endDate, terminalId);


            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public Task<IPagedList<VehicleDTO>> VehicleByStatus(int pageNumber, int pageSize, string searchTerm, DateModel search)
        {
            if (search.Status == VehicleStatus.All && search.Id == 0)
            {
                var vehicl = from veh in _vehicleRepo.GetAll()
                             join vehiclemodel in _vehicleModelRepo.GetAll() on veh.VehicleModelId equals vehiclemodel.Id

                             join vehicleLocation in _terminalRepo.GetAll() on veh.LocationId equals vehicleLocation.Id
                             into vehilceLocations
                             from vehilceLocation in vehilceLocations.DefaultIfEmpty()

                             join driver in _driversvc.GetAll() on veh.DriverId equals driver.Id
                             into drivers
                             from driver in drivers.DefaultIfEmpty()

                             where string.IsNullOrWhiteSpace(searchTerm)

                             || veh.RegistrationNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             || veh.Status.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             || vehilceLocation.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             || vehiclemodel.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             //|| drives.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             orderby veh.CreationTime descending

                             select new VehicleDTO
                             {
                                 Id = veh.Id,
                                 RegistrationNumber = veh.RegistrationNumber,
                                 ChasisNumber = veh.ChasisNumber,
                                 //VehicleModelId = veh.VehicleModelId,
                                 //VehicleModelName = veh.VehicleModel.Name,
                                 VehicleStatus = veh.Status,
                                 LocationId = veh.LocationId,
                                 EngineNumber = veh.EngineNumber,
                                 IMEINumber = veh.IMEINumber,
                                 DateCreated = veh.CreationTime,
                                 LocationName = vehilceLocation.Name,
                                 VehicleModelId = vehiclemodel.Id,
                                 VehicleModelName = vehiclemodel.Name,
                                 Type = veh.Type,
                                 Details = veh.RegistrationNumber + " ( " + veh.Status.ToString() + (veh.Status == VehicleStatus.Working ? " " : " IN " + vehilceLocation.Name) + " )",
                                 LicenseDate = veh.LicenseDate,
                                 InsuranceDate = veh.InsuranceDate,
                                 ExpiredLicenseDate = veh.LicenseDate.GetValueOrDefault().AddYears(1),
                                 Description = veh.Description,
                                 LicenseExpiration = veh.LicenseExpiration,
                                 InsuranceExpiration = veh.InsuranceExpiration,
                                 RoadWorthinessDate = veh.RoadWorthinessDate,
                                 RoadWorthinessExpiration = veh.RoadWorthinessExpiration

                             };

                return vehicl.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            else if (search.Status != VehicleStatus.All && search.Id != 0)
            {
                var vehicl = from veh in _vehicleRepo.GetAll().Where(x => x.Status == search.Status && x.Id == search.Id)
                             join vehiclemodel in _vehicleModelRepo.GetAll() on veh.VehicleModelId equals vehiclemodel.Id

                             join vehicleLocation in _terminalRepo.GetAll() on veh.LocationId equals vehicleLocation.Id
                             into vehilceLocations
                             from vehilceLocation in vehilceLocations.DefaultIfEmpty()

                             join driver in _driversvc.GetAll() on veh.DriverId equals driver.Id
                             into drivers
                             from driver in drivers.DefaultIfEmpty()

                             where string.IsNullOrWhiteSpace(searchTerm)

                             || veh.RegistrationNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             || veh.Status.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             || vehilceLocation.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             || vehiclemodel.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             //|| drives.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             orderby veh.CreationTime descending

                             select new VehicleDTO
                             {
                                 Id = veh.Id,
                                 RegistrationNumber = veh.RegistrationNumber,
                                 ChasisNumber = veh.ChasisNumber,
                                 //VehicleModelId = veh.VehicleModelId,
                                 //VehicleModelName = veh.VehicleModel.Name,
                                 VehicleStatus = veh.Status,
                                 LocationId = veh.LocationId,
                                 EngineNumber = veh.EngineNumber,
                                 IMEINumber = veh.IMEINumber,
                                 DateCreated = veh.CreationTime,
                                 LocationName = vehilceLocation.Name,
                                 VehicleModelId = vehiclemodel.Id,
                                 VehicleModelName = vehiclemodel.Name,
                                 Type = veh.Type,
                                 Details = veh.RegistrationNumber + " ( " + veh.Status.ToString() + (veh.Status == VehicleStatus.Working ? " " : " IN " + vehilceLocation.Name) + " )",
                                 LicenseDate = veh.LicenseDate,
                                 InsuranceDate = veh.InsuranceDate,
                                 ExpiredLicenseDate = veh.LicenseDate.GetValueOrDefault().AddYears(1),
                                 Description = veh.Description,
                                 LicenseExpiration = veh.LicenseExpiration,
                                 InsuranceExpiration = veh.InsuranceExpiration,
                                 RoadWorthinessDate = veh.RoadWorthinessDate,
                                 RoadWorthinessExpiration = veh.RoadWorthinessExpiration
                             };

                return vehicl.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
            }
            else
            {
                var vehicl = from veh in _vehicleRepo.GetAll().Where(x => x.Id == search.Id || x.Status == search.Status)
                             join vehiclemodel in _vehicleModelRepo.GetAll() on veh.VehicleModelId equals vehiclemodel.Id

                             join vehicleLocation in _terminalRepo.GetAll() on veh.LocationId equals vehicleLocation.Id
                             into vehilceLocations
                             from vehilceLocation in vehilceLocations.DefaultIfEmpty()

                             join driver in _driversvc.GetAll() on veh.DriverId equals driver.Id
                             into drivers
                             from driver in drivers.DefaultIfEmpty()

                             where string.IsNullOrWhiteSpace(searchTerm)

                             || veh.RegistrationNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             || veh.Status.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             || vehilceLocation.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             || vehiclemodel.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             //|| drives.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                             orderby veh.CreationTime descending

                             select new VehicleDTO
                             {
                                 Id = veh.Id,
                                 RegistrationNumber = veh.RegistrationNumber,
                                 ChasisNumber = veh.ChasisNumber,
                                 //VehicleModelId = veh.VehicleModelId,
                                 //VehicleModelName = veh.VehicleModel.Name,
                                 VehicleStatus = veh.Status,
                                 LocationId = veh.LocationId,
                                 EngineNumber = veh.EngineNumber,
                                 IMEINumber = veh.IMEINumber,
                                 DateCreated = veh.CreationTime,
                                 LocationName = vehilceLocation.Name,
                                 VehicleModelId = vehiclemodel.Id,
                                 VehicleModelName = vehiclemodel.Name,
                                 Type = veh.Type,
                                 Details = veh.RegistrationNumber + " ( " + veh.Status.ToString() + (veh.Status == VehicleStatus.Working ? " " : " IN " + vehilceLocation.Name) + " )",
                                 LicenseDate = veh.LicenseDate,
                                 InsuranceDate = veh.InsuranceDate,
                                 ExpiredLicenseDate = veh.LicenseDate.GetValueOrDefault().AddYears(1),
                                 Description = veh.Description,
                                 LicenseExpiration = veh.LicenseExpiration,
                                 InsuranceExpiration = veh.InsuranceExpiration,
                                 RoadWorthinessDate = veh.RoadWorthinessDate,
                                 RoadWorthinessExpiration = veh.RoadWorthinessExpiration
                             };

                return vehicl.AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
            }

        }
        public Task<List<VehicleDTO>> GetVehiclesInWorkshop()
        {
            var vehicles =
               from vehicle in _vehicleRepo.GetAll()

               join vehiclemodel in _vehicleModelRepo.GetAll() on vehicle.VehicleModelId equals vehiclemodel.Id

               join vehicleLocation in _terminalRepo.GetAll() on vehicle.LocationId equals vehicleLocation.Id
               into vehilceLocations
               from vehilceLocation in vehilceLocations.DefaultIfEmpty()

               where vehicle.Status == VehicleStatus.InWorkshop /*|| vehicle.Status == VehicleStatus.BrokenDown || vehicle.Status == VehicleStatus.Accidented*/
               select new VehicleDTO
               {
                   Details = vehicle.RegistrationNumber + " ( " + vehicle.Status.ToString() + (vehicle.Status == VehicleStatus.Working ? " " : " IN " + vehilceLocation.Name) + " )",
                   Id = vehicle.Id,
                   RegistrationNumber = vehicle.RegistrationNumber,
                   ChasisNumber = vehicle.ChasisNumber,
                   EngineNumber = vehicle.EngineNumber,
                   IMEINumber = vehicle.IMEINumber,
                   Type = vehicle.Type,
                   LocationId = vehilceLocation.Id,
                   LocationName = vehilceLocation.Name,
                   VehicleModelId = vehiclemodel.Id,
                   VehicleModelName = vehiclemodel.Name,
                   IsOperational = vehicle.IsOperational
               };

            return vehicles.AsNoTracking().ToListAsync();
        }

        public bool UpdateVehicleStatus(int vehiclestatusinputid, VehicleStatus? status)
        {
            if (vehiclestatusinputid == 0 || status == null) { return false; }
            var v = _vehicleRepo.Get(vehiclestatusinputid);
            v.Status = status.Value;
            _vehicleRepo.Update(v);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}