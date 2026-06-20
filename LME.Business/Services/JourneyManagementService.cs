using System;
using System.Threading.Tasks;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using LME.Core.Timing;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using System.Linq;
using System.Collections.Generic;
using LME.Core.Exceptions;
using IPagedList;
using LME.Core.Domain.Entities;
using LME.Core.Utils;
using LME.Data.efCore.Context;
using LME.Data.Utils.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LME.Business.Services
{
    public interface IJourneyManagementService
    {
        Task AddJourneyManagementFromManifest(Guid vehicleTripRegistrationId, JourneyType loaded);
        Task<List<JourneyDto>> GetIncomingJournies(int terminalId, DateTime? StartDate = null, DateTime? EndDate = null);
        Task<List<JourneyDto>> GetOutgoingJournies(int terminalId, DateTime? StartDate = null, DateTime? EndDate = null);
        Task<List<VehicleTripRegistrationDTO>> GetIncomingBlowJournies(string username);
        IQueryable<JourneyManagement> GetAll();
        JourneyManagement GetJourneyManagementByVehicleTripRegistrationId(Guid Id);
        Task ReceiveJourney(Guid journeyManagementId);
        Task ApproveJourney(Guid journeyManagementId);
        Task TransloadJourney(TransloadDTO transload);
        Task<IPagedList<TransloadDTO>> GetTransloadedVehicles(int pageNumber, int pageSize, string query, DateModel search, string email);
    }

    public class JourneyManagementService : IJourneyManagementService
    {
        private readonly IVehicleTripRegistrationService _vehicleTripSvc;
        private readonly IRepository<JourneyManagement, Guid> _repo;
        private readonly IRepository<VehicleTripRegistration, Guid> _vtripRepo;
        private readonly IRepository<Route> _routeRepo;
        private readonly IRepository<Trip, Guid> _tripRepo;
        private readonly IRepository<Terminal> _terminalRepo;
        private readonly IServiceHelper _serviceHelper;
        private readonly ITerminalService _terminalSvc;
        private readonly IEmployeeService _employeeSvc;
        private readonly IUserService _userSvc;
        private readonly IVehicleService _vehicleService;
        private readonly IRepository<Vehicle> _vehiclerepo;
        private readonly IDriverService _driverService;
        private readonly ISeatManagementService _seatManagementService;
        private readonly IRepository<Manifest,Guid> _manifestService;


        private readonly IUnitOfWork _uow;

        public JourneyManagementService(
            IVehicleTripRegistrationService vehicleTripSvc, IRepository<VehicleTripRegistration, Guid> vtriprepo,
            IRepository<JourneyManagement, Guid> repo, IUnitOfWork uow, IRepository<Trip, Guid> tripRepo, IRepository<Terminal> terminalRepo,
             IRepository<Route> routeRepo, IServiceHelper serviceHelper, ITerminalService terminalSvc,IVehicleService vehicleService,IDriverService  driverService,
             ISeatManagementService seatManagementService,IRepository<Vehicle> vehiclerepo, IUserService userSvc, IEmployeeService employeeSvc, IRepository<Manifest, Guid> manifestService
             )
        {
            _vehicleTripSvc = vehicleTripSvc;
            _repo = repo;
            _uow = uow;
            _vtripRepo = vtriprepo;
            _tripRepo = tripRepo;
            _terminalRepo = terminalRepo;
            _routeRepo = routeRepo;
            _serviceHelper = serviceHelper;
            _terminalSvc = terminalSvc;
            _vehicleService = vehicleService;
            _driverService = driverService;
            _seatManagementService = seatManagementService;
            _vehiclerepo = vehiclerepo;
            _employeeSvc = employeeSvc;
            _userSvc = userSvc;
            _manifestService = manifestService;
        }

        public bool IfExist(Guid id)
        {
            var exist = from hire in _repo.GetAll()
                        where hire.VehicleTripRegistrationId == id
                        select new JourneyManagement
                        {
                            Id = hire.Id
                        };

            return exist.FirstOrDefault() == null ? false : true;
        }

        public async Task AddJourneyManagementFromManifest(Guid vehicleTripRegistrationId, JourneyType journeyType)
        {
            if (!await _repo.ExistAsync(v => v.VehicleTripRegistrationId == vehicleTripRegistrationId))
            {
                var vehicleTrip = await _vehicleTripSvc.GetVehicleTripRegistrationDTO(vehicleTripRegistrationId);
                var journeyManagement = new JourneyManagement
                {
                    VehicleTripRegistrationId = vehicleTripRegistrationId,
                    JourneyStatus = JourneyStatus.Pending,
                    JourneyType = JourneyType.Loaded,
                    JourneyDate = vehicleTrip?.DepartureDate ?? Clock.Now
                };
                _repo.Insert(journeyManagement);

            }
        }
        public async Task ApproveJourney(Guid journeyManagementId)
        {

            var GetJnyID = _repo.GetAll().Where(x => x.VehicleTripRegistrationId == journeyManagementId);
            var journey = _repo.Get(GetJnyID.FirstOrDefault().Id);
            dynamic journeyb = "";

            // Get duplicated records 
            var IsDuplicate = _repo.GetAll().Where(x => x.VehicleTripRegistrationId == journey.VehicleTripRegistrationId);

            if (IsDuplicate.Count().ToString() == "2")
            {
                // delete duplicated record
                IsDuplicate.FirstOrDefault().IsDeleted = true;
                await _uow.SaveChangesAsync();

                var NewjourneyManagementId = _repo.GetAll().Where(x => x.VehicleTripRegistrationId == journey.VehicleTripRegistrationId);
                //var NewjourneyManagementId = IsDuplicate.Skip(0).FirstOrDefault().Id;
                journeyb = _repo.Get(NewjourneyManagementId.FirstOrDefault().Id);
                // Update 
                journeyb.JourneyStatus = JourneyStatus.InTransit;
                journeyb.ApprovedBy = _serviceHelper.GetCurrentUserEmail() ?? "Anon";
                journeyb.LastModificationTime = DateTime.Now;

                //Update Vehicle Status
                var IsVhtrp = _vehicleTripSvc.GetAll().Where(x => x.Id == NewjourneyManagementId.FirstOrDefault().VehicleTripRegistrationId);
                var IsVehicle = _vehiclerepo.GetAll().Where(x => x.RegistrationNumber == IsVhtrp.FirstOrDefault().PhysicalBusRegistrationNumber);
                IsVehicle.FirstOrDefault().Status = VehicleStatus.InTransit;

            }
            else
            {
                journeyb = _repo.Get(GetJnyID.FirstOrDefault().Id);
                journeyb.JourneyStatus = JourneyStatus.InTransit;
                journeyb.ApprovedBy = _serviceHelper.GetCurrentUserEmail() ?? "Anon";
                journeyb.LastModificationTime = DateTime.Now;

                //Update Vehicle Status
                var NewjourneyManagementId = _repo.GetAll().Where(x => x.VehicleTripRegistrationId == journeyManagementId);
                var IsVhtrp = _vehicleTripSvc.GetAll().Where(x => x.Id == NewjourneyManagementId.FirstOrDefault().VehicleTripRegistrationId);
                var IsVehicle = _vehiclerepo.GetAll().Where(x => x.RegistrationNumber == IsVhtrp.FirstOrDefault().PhysicalBusRegistrationNumber);
                IsVehicle.FirstOrDefault().Status = VehicleStatus.InTransit;
            }

           

            await _repo.UpdateAsync(journeyb);
            await _uow.SaveChangesAsync();
        }
        public async Task ReceiveJourney(Guid journeyManagementId)
        {
            var journey = _repo.Get(journeyManagementId);

            journey.JourneyStatus = JourneyStatus.Received;
            journey.ReceivedBy = _serviceHelper.GetCurrentUserEmail() ?? "Anon";
            journey.LastModificationTime = DateTime.Now;
            await _repo.UpdateAsync(journey);
            await _uow.SaveChangesAsync();
        }
        public  Task<List<JourneyDto>> GetIncomingJournies(int terminalId, DateTime? StartDate = null, DateTime? EndDate = null)
        {
            StartDate = StartDate ?? DateTime.Now.Date;
            EndDate = EndDate ?? DateTime.Now;
            var journeys = from jney in _repo.GetAll()
                           join vrtip in _vtripRepo.GetAll()
                           on jney.VehicleTripRegistrationId equals vrtip.Id
                           join trip in _tripRepo.GetAll()
                           on vrtip.TripId equals trip.Id
                           join route in _routeRepo.GetAll()
                           on trip.RouteId equals route.Id
                           join destinationTerminal in _terminalRepo.GetAll()
                           on route.DestinationTerminalId equals destinationTerminal.Id

                          where (vrtip.DepartureDate >= StartDate && vrtip.DepartureDate <= EndDate) && (destinationTerminal.Id == terminalId)
                          && (jney.JourneyStatus == JourneyStatus.InTransit) 
                          select new JourneyDto
                          {
                              ApprovedBy = jney.ApprovedBy ?? "anon",
                              AvailableOnline = trip.AvailableOnline,
                              DriverFee = route.DriverFee,
                              DepartureDate = vrtip.DepartureDate,
                              RouteName = route.Name ,
                              JourneyStatus = jney.JourneyStatus,
                              DepartureTerminalName = route.DepartureTerminal == null?  "NA"  : route.DepartureTerminal.Name,
                              DestinationTerminalName = destinationTerminal.Name,
                              JourneyType = jney.JourneyType,
                              DepartureTime = trip.DepartureTime,
                              DispatchFee = route.DispatchFee,
                              LoaderFee = route.LoaderFee,
                              ManifestPrinted = vrtip.ManifestPrinted,
                              AppovedBy = jney.ApprovedBy ?? "anon",
                              TripCode = trip.TripCode,
                              JourneyManagementId = jney.Id,
                              PhysicalBusRegistrationNumber = vrtip.PhysicalBusRegistrationNumber
                          };

            return Task.FromResult(journeys.ToList());
        }
        public  Task<List<JourneyDto>> GetOutgoingJournies(int terminalId, DateTime? StartDate = null, DateTime? EndDate = null)
        {
            StartDate = StartDate ?? DateTime.Now.Date;
            EndDate = EndDate ?? DateTime.Now;
            var journeys = (from jney in _repo.GetAll()
                           join vrtip in _vtripRepo.GetAll()
                           on jney.VehicleTripRegistrationId equals vrtip.Id
                           join trip in _tripRepo.GetAll()
                           on vrtip.TripId equals trip.Id
                           join route in _routeRepo.GetAll()
                           on trip.RouteId equals route.Id
                           join departureTerminal in _terminalRepo.GetAll()
                           on route.DepartureTerminalId equals departureTerminal.Id

                           where (vrtip.DepartureDate >= StartDate && vrtip.DepartureDate <= EndDate) && (departureTerminal.Id == terminalId)
                           && (jney.JourneyStatus == JourneyStatus.Pending)
                           select new JourneyDto
                           {
                               ApprovedBy = jney.ApprovedBy ?? "anon",
                               AvailableOnline = trip.AvailableOnline,
                               DriverFee = route.DriverFee,
                               DepartureDate = vrtip.DepartureDate,
                               RouteName = route.Name,
                               JourneyStatus = jney.JourneyStatus,
                               DepartureTerminalName = route.DestinationTerminal == null ? "NA" : route.DestinationTerminal.Name,
                               DestinationTerminalName = departureTerminal.Name,
                               JourneyType = jney.JourneyType,
                               DepartureTime = trip.DepartureTime,
                               DispatchFee = route.DispatchFee,
                               LoaderFee = route.LoaderFee,
                               ManifestPrinted = vrtip.ManifestPrinted,
                               AppovedBy = jney.ApprovedBy ?? "anon",
                               TripCode = trip.TripCode,
                               //JourneyManagementId = jney.Id,
                               PhysicalBusRegistrationNumber = vrtip.PhysicalBusRegistrationNumber,
                               VehicleTripRegistrationId = jney.VehicleTripRegistrationId
                           }).Distinct();

            return Task.FromResult(journeys.ToList());

        }
        public IQueryable<JourneyManagement> GetAll()
        {
            return _repo.GetAllIncluding(x => x.CaptainFee, y => y.Id, y => y.JourneyStatus, y=> y.JourneyType);

        }
        public JourneyManagement GetJourneyManagementByVehicleTripRegistrationId(Guid Id)
        {
            return _repo.GetAll().Where(j=> j.VehicleTripRegistrationId == Id).FirstOrDefault();
        }
        public Task<List<VehicleTripRegistrationDTO>> GetIncomingBlowJournies(string username)
        {
            var startDate = DateTime.Now.Date;
            var endDate = DateTime.Now;
            var terminalId = _terminalSvc.GetLoginEmployeeTerminal(username).Result;


            var journeys = from jney in _repo.GetAll()
                           join vrtip in _vtripRepo.GetAll()
                           on jney.VehicleTripRegistrationId equals vrtip.Id
                           join trip in _tripRepo.GetAll()
                           on vrtip.TripId equals trip.Id
                           join route in _routeRepo.GetAll()
                           on trip.RouteId equals route.Id
                           join destinationTerminal in _terminalRepo.GetAll()
                           on route.DestinationTerminalId equals destinationTerminal.Id

                           where (vrtip.DepartureDate >= startDate && vrtip.DepartureDate <= endDate) && (destinationTerminal.Id == terminalId.Id) 
                           && (jney.JourneyStatus == JourneyStatus.InTransit) && (jney.JourneyType == JourneyType.Blown) && (vrtip.IsBlownBus == true)
                           select new VehicleTripRegistrationDTO
                           {
                               Id = vrtip.Id,
                               DepartureDate = vrtip.DepartureDate,
                               DriverCode = vrtip.DriverCode,
                               PhysicalBusRegistrationNumber = vrtip.PhysicalBusRegistrationNumber,
                               JourneyType = vrtip.JourneyType,
                               RouteName = trip.Route.Name
                           };

            return Task.FromResult(journeys.ToList());
        }

        public async Task TransloadJourney(TransloadDTO transload)
        {
            try
            {
                //Get Employee
                var email = await _userSvc.FindByNameAsync(_serviceHelper.GetCurrentUserEmail());

                var employee = await _employeeSvc.GetEmployeesByemailAsync(email.Email);

                //Get Journey with VehicleTripId
                var VjourneyId = from Journey in _repo.GetAll()
                                    join manif in _manifestService.GetAll() on Journey.VehicleTripRegistrationId equals manif.VehicleTripRegistrationId
                                    where manif.VehicleTripRegistrationId == transload.VehicleTripRegistrationId && manif.IsPrinted == true && Journey.JourneyStatus == JourneyStatus.InTransit
                                    select new TransloadDTO { JourneyManagementId = Journey.Id };
                //select Journey.Id;
                //Get Transloaded Journey and Update
                var FirstVjourneyId = VjourneyId?.FirstOrDefault();
                var existingJourneyManagement = await _repo.GetAsync(FirstVjourneyId.JourneyManagementId);

                if (existingJourneyManagement == null)
                {
                    throw await _serviceHelper.GetExceptionAsync(ErrorConstants.JOURNEY_MANAGEMENT_NOT_EXIST);
                }
                transload.JourneyManagementId = VjourneyId.FirstOrDefault().JourneyManagementId;

                //existingJourneyManagement.Id = transload.JourneyManagementId;
                existingJourneyManagement.TripEndTime = DateTime.Now;
                existingJourneyManagement.JourneyStatus = JourneyStatus.Transloaded;
                existingJourneyManagement.TransloadedDate = DateTime.Now;
                existingJourneyManagement.TransloadedBy = employee.Email;
                existingJourneyManagement.JourneyType = JourneyType.Transload;


                //Get Vehicle Trip and Update
                var existingVehicleTrip = await _repo.GetAsync(transload.JourneyManagementId);

                if (existingVehicleTrip == null)
                {
                    throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VEHICLETRIP_NOT_EXIST);
                }
                var VehicleTripDetail = await _vehicleTripSvc.GetAsync(existingVehicleTrip.VehicleTripRegistrationId);


                //save a new VehicleTripRegistration
                var vehicleTrip = new VehicleTripRegistration();
                vehicleTrip.DriverCode = transload.PilotCode;
                vehicleTrip.PhysicalBusRegistrationNumber = transload.PhysicalBusRegistrationNumber;
                vehicleTrip.DepartureDate = existingVehicleTrip.JourneyDate;
                vehicleTrip.IsVirtualBus = false;
                vehicleTrip.IsBusFull = false;
                vehicleTrip.TripId = VehicleTripDetail.TripId;
                vehicleTrip.IsBlownBus = false;
                vehicleTrip.VehicleModelId = VehicleTripDetail.VehicleModelId;
                vehicleTrip.JourneyType = JourneyType.Rescue;
                vehicleTrip.ManifestPrinted = false;

                _vehicleTripSvc.Add(vehicleTrip);

                //Get transloaded Vehicle and Update
                var transloadedVehicleDto = await _vehicleService.GetVehiclesByRegNum(transload.TransloadedVehicle);

                if (transloadedVehicleDto == null)
                {
                    throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VEHICLE_NOT_EXIST);
                }

                //Need to get vehicle Id 
                var GetVehicleId = await _vehicleService.GetVehiclesByRegNum(transload.TransloadedVehicle);

                var transloadedVehicle = await _vehiclerepo.GetAsync(GetVehicleId.Id);
                transloadedVehicle.LocationId = transload.TransloadTerminal;
                transloadedVehicle.Status = transload.VehicleStatus;

                //Get rescue Vehicle and Update
                var rescueVehicleDto = await _vehicleService.GetVehiclesByRegNum(transload.PhysicalBusRegistrationNumber);
                if (rescueVehicleDto == null)
                {
                    throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VEHICLE_NOT_EXIST);
                }
                var rescueVehicle = await _vehiclerepo.GetAsync(rescueVehicleDto.Id);
                //rescueVehicle.LocationId = null;
                rescueVehicle.Status = VehicleStatus.Working;

                //Get transloaded Pilot and Update
                var transloadedPilotDto = await _driverService.GetDriverByCodeAsync(transload.TransloadedPilot);
                if (transloadedPilotDto == null)
                {
                    throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);
                }
                var transloadedPilot = await _driverService.GetDriverById(transloadedPilotDto.Id);
                transloadedPilot.DriverStatus = DriverStatus.Idle;

                //Get rescue Pilot and Update
                var rescuePilotDto = await _driverService.GetDriverByCodeAsync(transload.PilotCode);
                if (rescuePilotDto == null)
                {
                    throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DRIVER_NOT_EXIST);

                }
                var rescuePilot = await _driverService.GetDriverById(rescuePilotDto.Id);
                rescuePilot.DriverStatus = DriverStatus.OnAJourney;


                //Commit all changes
                await _uow.SaveChangesAsync();

                Guid vehicleTripId = vehicleTrip.Id;

                //Get All Passengers
                var listOfSeat =
                await _seatManagementService.GetByVehicleTripIdAsync(transload.VehicleTripRegistrationId);

                //Transload Passengers to new trips
                foreach (var seat in listOfSeat)
                {
                    var seatManagement = new SeatManagement
                    {
                        VehicleTripRegistrationId = vehicleTripId,
                        SeatNumber = (byte)seat.SeatNumber,
                        RemainingSeat = seat.RemainingSeat,
                        BookingReferenceCode = seat.BookingReferenceCode,
                        MainBookerReferenceCode = seat.MainBookerReferenceCode,
                        NextOfKinName = seat.NextOfKinName,
                        PhoneNumber = seat.PhoneNumber,
                        FromTransload = true,
                        Amount = seat.Amount,
                        Discount = seat.Discount.GetValueOrDefault(),
                        NextOfKinPhoneNumber = seat.NextOfKinPhoneNumber,
                        PickupPointImage = seat.PickupPointImage,
                        FullName = seat.FullName,
                        Gender = seat.Gender,
                        PassengerType = seat.PassengerType,
                        PaymentMethod = seat.PaymentMethod,
                        BookingStatus = seat.BookingStatus,
                        PickupStatus = seat.PickupStatus,
                        BookingType = seat.BookingType,
                        TravelStatus = seat.TravelStatus,
                        IsMainBooker = seat.IsMainBooker,
                        HasReturn = seat.HasReturn,
                        IsReturn = seat.IsReturn,
                        RouteId = seat.RouteId,
                        PickUpPointId = seat.PickUpPointId,
                        NoOfTicket = seat.NoOfTicket,
                        SubRouteId = seat.SubRouteId,
                        BookingId = seat.BookingId
                    };
                    _seatManagementService.Add(seatManagement);
                }

                var existingManifest = _manifestService.GetAll().Where(m => m.VehicleTripRegistrationId == transload.VehicleTripRegistrationId).FirstOrDefault();
                if (transload.NewDriverFee > existingManifest.Amount)
                {
                    transload.NewDriverFee = existingManifest.Amount;
                }

                //Create New Manifest
                var manifestManagement = new Manifest
                {
                    NumberOfSeats = listOfSeat.Count,
                    Employee = _serviceHelper.GetCurrentUserEmail(),
                    VehicleTripRegistrationId = vehicleTripId,
                    DriverFee = transload.NewDriverFee,
                    IsPrinted = true,
                    CreatorUserId = _serviceHelper.GetCurrentUserId(),
                };
                await _manifestService.InsertAsync(manifestManagement);

                //update existing manifest
                existingManifest.DriverFee = existingManifest.DriverFee - transload.NewDriverFee;
                await _manifestService.UpdateAsync(existingManifest);

                //Create New Journey
                var journeyManagement = new JourneyManagement
                {
                    VehicleTripRegistrationId = vehicleTripId,
                    JourneyStatus = JourneyStatus.InTransit,
                    JourneyType = JourneyType.Rescue,
                    JourneyDate = transload.JourneyDate,
                    TripStartTime = DateTime.Now,
                    TransloadedJourneyId = transload.JourneyManagementId,
                    CreatorUserId = employee.Id,
                    DispatchFee = existingJourneyManagement.DispatchFee,
                    TransloadedDate = DateTime.Now,
                    TransloadedBy = employee.Email,
                    //CaptainFee = existingJourneyManagement.CaptainFee,
                    CaptainTripStatus = (int)DriverStatus.Started,

                };
                _repo.Insert(journeyManagement);
                await _uow.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IPagedList<TransloadDTO>> GetTransloadedVehicles(int pageNumber, int pageSize, string query, DateModel search, string email)
        {
           
            if (search.Id != 0)
            {
                //Get employee email
                var emplo = _employeeSvc.GetEmployee(search.Id);
                email = emplo.Result.Email;
            }              

            var vehs = await _uow
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<TransloadDTO>(@"Exec sp_TransloadReport", search.StartDate, search.EndDate, email);

            await _uow.SaveChangesAsync();

            return vehs.ToPagedList(pageNumber, pageSize);
        }
    }
}
