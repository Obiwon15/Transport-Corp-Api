using IPagedList;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using LME.Core.Timing;
using LME.Data.efCore.Context;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using LME.Data.Utils.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LME.Business.Services
{
    public interface IBookingReportService
    {
        Task<List<BookingReportDto>> GetBookingReport(BookingReportQueryDto queryDto);
        Task<List<BookedTripsDto>> BookedTrips(BookedTripsQueryDto queryDto);
        Task<List<BookedTripsDto>> BookedTripsExport(BookedTripsQueryDto queryDto);
        Task<List<BookingSalesReport>> BookingSalesReport(BookingSalesReportQueryDto queryDto);
        Task<List<PassengerReportDto>> PassengerReport(PassengerReportQueryDto queryDto);
        Task<List<SalesPerBusDTO>> SalesByBus(SalesByBusQueryDto queryDto);
        Task<List<DriverSalaryReportModel>> DriverSalaryReport(SalaryReportQuery queryDto);
        Task<List<HireRequestDTO>> HiredTripReportAsync(HiredTripRequestDTO queryDto);
        Task<List<JourneyChartDto>> JourneyChartReport(JourneyChartQueryDto queryDto);
        Task<List<JourneyChartDto>> JourneyChartForStateTerminals(JourneyChartQueryDto queryDto);
        Task<SalesSummaryDTO> GetSalesSummary();
        Task<BookingSummaryDto> GetBookingSummary();
        Task<List<JourneyDetailDisplayDTO>> JourneyChartForTerminals(JourneyChartQueryDto details);
        Task<List<SalesReportDTO>> TotalSalesPerState(DateModel date);
        Task<List<SalesReportDTO>> TotalTerminalSalesInState(DateModel date);
        Task<List<SalesReportDTO>> TotalTerminalSalesSummary(DateModel date);
        Task<List<SalesReportDTO>> TotalRevenuePerState(DateModel date);
        Task<List<SalesReportDTO>> TotalTerminalRevenueInState(DateModel date);
        Task<List<SalesReportDTO>> TotalTerminalRevenueSummary(DateModel date);
        Task<List<JourneyDetailDisplayDTO>> JourneyChartsDetailsByState(JourneyChartQueryDto details);
        Task<List<HireBusDTO>> HireTravelled(HiredTripRequestDTO queryDto);

        Task<List<HirePassengerDTO>> GetAllHirePassengers(Guid Id);
        
        //Task<List<OperationReportDTO>> GetAllOperationReports();
        Task <OperationReportDTO> GetAllOperationReports();
    }
    public class BookingReportService : IBookingReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISeatManagementService _seatManagementService;
        private readonly IVehicleTripRegistrationService _vehicleTripService;
        private readonly ITripService _tripService;
        private readonly IRouteService _routeService;
        private readonly IManifestService _manifestService;
        private readonly IRepository<HirePassenger> _hirePassRepo;
        private readonly IRepository<Vehicle> _vehicleService;
        private readonly IRepository<Manifest, Guid> _maniService;

        public BookingReportService(IUnitOfWork unitOfWork, ISeatManagementService seatManagementService,
            IRepository<HirePassenger> hirePassRepo, IRepository<Vehicle> vehicleService,
            IVehicleTripRegistrationService vehicleTripService,
            ITripService tripService,
            IRouteService routeService,
            IManifestService manifestService, IRepository<Manifest, Guid> maniService) 
        {
            _unitOfWork = unitOfWork;
            _seatManagementService = seatManagementService;
            _hirePassRepo = hirePassRepo;
            _vehicleService = vehicleService;
            _vehicleTripService = vehicleTripService;
            _tripService = tripService;
            _routeService = routeService;
            _manifestService = manifestService;
            _maniService = maniService;
        }
        public async Task<List<BookingReportDto>> GetBookingReport(BookingReportQueryDto queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;
            }

            var reports = await _unitOfWork
                .GetDbContext<ApplicationDbContext>()
                .Database.ExecuteSqlToObject<BookingReportDto>(@"Exec Sp_BookingReport",
                                                                queryDto.TerminalId, queryDto.Keyword, queryDto.BookingType, queryDto.BookingStatus,  queryDto.CreatedBy , queryDto.ReferenceCode, 
                                                                queryDto.StartDate, queryDto.EndDate, queryDto.PageIndex, queryDto.PageSize);

            return reports.ToList();
        }
        public async Task<List<BookedTripsDto>> BookedTrips(BookedTripsQueryDto queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;
            }
            //queryDto.PhysicalBusRegisterationNumber = string.IsNullOrEmpty(queryDto.PhysicalBusRegisterationNumber) ? null : queryDto.PhysicalBusRegisterationNumber;


            var report =
                (from seat in _seatManagementService.GetAll()
                 join vehicleTrips in _vehicleTripService.GetAll() on seat.VehicleTripRegistrationId equals vehicleTrips.Id
                 join trip in _tripService.GetAll() on vehicleTrips.TripId equals trip.Id
                 join route in _routeService.GetAll() on trip.RouteId equals route.Id
                 join manifest in _maniService.GetAll() on seat.VehicleTripRegistrationId equals manifest.VehicleTripRegistrationId
                 join vehicle in _vehicleService.GetAll() on vehicleTrips.PhysicalBusRegistrationNumber equals vehicle.RegistrationNumber


                 where (BookingTypes)seat.BookingType == (BookingTypes)queryDto.BookingType
                 //vehicleTrips.CreationTime >= queryDto.StartDate.Value && vehicleTrips.CreationTime <= queryDto.EndDate.Value// &&
                 //(BookingTypes)seat.BookingType == (BookingTypes)queryDto.BookingType &&
                 //(queryDto.PhysicalBusRegisterationNumber == null || queryDto.PhysicalBusRegisterationNumber == "" || vehicleTrips.PhysicalBusRegistrationNumber == queryDto.PhysicalBusRegisterationNumber) &&
                 //(queryDto.DepartureTerminalId == route.DepartureTerminalId) &&
                 //(manifest.IsPrinted == true)

                 select new BookedTripsDto
                 {
                     VehicleTripRegistrationId = vehicleTrips.Id,
                     //PhysicalBusRegistrationNumber = vehicleTrips.PhysicalBusRegistrationNumber,
                     //IsPrinted = manifest.IsPrinted,
                     //RouteName = route.Name,
                     //ManifestPrintedTime = (DateTime)manifest.ManifestPrintedTime,
                     //DepartureTime = trip.DepartureTime,
                     //DepartureDate = vehicleTrips.DepartureDate,
                     //SeatsBooked = _seatManagementService.GetAll().Where(x => x.VehicleTripRegistrationId == vehicleTrips.Id).Count()

                 });



            var reports = await _unitOfWork
               .GetDbContext<ApplicationDbContext>()
               .Database.ExecuteSqlToObject<BookedTripsDto>(@"Exec Sp_BookedBusesReports", queryDto.BookingType,
                                                            queryDto.PhysicalBusRegisterationNumber, queryDto.StartDate, queryDto.EndDate, queryDto.IsPrinted, queryDto.DepartureTerminalId);


            

            return reports.ToList();
        }
        public async Task<List<BookedTripsDto>> BookedTripsExport(BookedTripsQueryDto queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;
            }
            queryDto.PhysicalBusRegisterationNumber = string.IsNullOrEmpty(queryDto.PhysicalBusRegisterationNumber) ? null : queryDto.PhysicalBusRegisterationNumber;


            var report =
                (from seat in _seatManagementService.GetAll()
                 join vehicleTrips in _vehicleTripService.GetAll() on seat.VehicleTripRegistrationId equals vehicleTrips.Id
                 join trip in _tripService.GetAll() on vehicleTrips.TripId equals trip.Id
                 join route in _routeService.GetAll() on trip.RouteId equals route.Id
                 join manifest in _maniService.GetAll() on seat.VehicleTripRegistrationId equals manifest.VehicleTripRegistrationId
                 join vehicle in _vehicleService.GetAll() on vehicleTrips.PhysicalBusRegistrationNumber equals vehicle.RegistrationNumber


                 //where vehicleTrips.CreationTime >= queryDto.StartDate.Value && vehicleTrips.CreationTime <= queryDto.EndDate.Value// &&
                 //(BookingTypes)seat.BookingType == (BookingTypes)queryDto.BookingType &&
                 //(queryDto.PhysicalBusRegisterationNumber == null || queryDto.PhysicalBusRegisterationNumber == "" || vehicleTrips.PhysicalBusRegistrationNumber == queryDto.PhysicalBusRegisterationNumber) &&
                 //(queryDto.DepartureTerminalId == route.DepartureTerminalId) &&
                 //(manifest.IsPrinted == true)

                 select new BookedTripsDto
                 {
                     VehicleTripRegistrationId = vehicleTrips.Id,
                     PhysicalBusRegistrationNumber = vehicleTrips.PhysicalBusRegistrationNumber,
                     IsPrinted = manifest.IsPrinted,
                     RouteName = route.Name,
                     ManifestPrintedTime = (DateTime)manifest.ManifestPrintedTime,
                     DepartureTime = trip.DepartureTime,
                     DepartureDate = vehicleTrips.DepartureDate,
                     //SeatsBooked = _seatManagementService.GetAll().Where(x => x.VehicleTripRegistrationId == vehicleTrips.Id).Count()

                 });
            queryDto.DepartureTerminalId = queryDto.TerminalId;
            IEnumerable<BookedTripsDto> reports;

            reports = await _unitOfWork
               .GetDbContext<ApplicationDbContext>()
               .Database.ExecuteSqlToObject<BookedTripsDto>(@"Exec Sp_BookedBusesReportsExport", queryDto.BookingType,
                                                            queryDto.PhysicalBusRegisterationNumber, queryDto.StartDate, queryDto.EndDate, queryDto.IsPrinted, queryDto.DepartureTerminalId);

            return reports.ToList();

            //return reports.ToList();
        }

        public async Task<List<BookingSalesReport>> BookingSalesReport(BookingSalesReportQueryDto queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;
            }
            queryDto.TerminalId = queryDto.TerminalId == 0 ? null : queryDto.TerminalId;
            queryDto.PaymentMethod = queryDto.PaymentMethod == 0 ? null : queryDto.PaymentMethod;
            queryDto.StateId = queryDto.StateId == 0 ? null : queryDto.StateId;
            queryDto.RouteId = queryDto.RouteId == 0 ? null : queryDto.RouteId;

            var reports = await _unitOfWork
                .GetDbContext<ApplicationDbContext>()
                .Database.ExecuteSqlToObject<BookingSalesReport>(@"Exec Sp_Salesreport", 
                queryDto.RouteId, queryDto.TerminalId,queryDto.StateId, queryDto.PaymentMethod, queryDto.CreatedBy, queryDto.StartDate, queryDto.EndDate);

            return reports.ToList();
        }

        public async Task<List<PassengerReportDto>> PassengerReport(PassengerReportQueryDto queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;
            }

            var reports = await _unitOfWork
                .GetDbContext<ApplicationDbContext>()
                .Database.ExecuteSqlToObject<PassengerReportDto>(@"Exec Sp_PassengerReport",
                queryDto.Keyword, queryDto.StartDate, queryDto.EndDate);

            return reports.ToList();
        }
        public async Task<List<SalesPerBusDTO>> SalesByBus(SalesByBusQueryDto queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;
            }

            var reports = await _unitOfWork
                .GetDbContext<ApplicationDbContext>()
                .Database.ExecuteSqlToObject<SalesPerBusDTO>(@"Exec Sp_SalesByBus",
               queryDto.StartDate, queryDto.EndDate);

            return reports.ToList();
        }
        public async Task<List<DriverSalaryReportModel>> DriverSalaryReport(SalaryReportQuery queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;
            }

            var reports = await _unitOfWork
                .GetDbContext<ApplicationDbContext>()
                .Database.ExecuteSqlToObject<DriverSalaryReportModel>(@"Exec Sp_DriverSalary", queryDto.DriverCode,
               queryDto.StartDate, queryDto.EndDate);

            return reports.ToList();
        }
        public async Task<List<HireRequestDTO>> HiredTripReportAsync(HiredTripRequestDTO queryDto)
        {
            if (queryDto.StartDate == null) {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null) {
                queryDto.EndDate = Clock.Now;
            }

            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<HireRequestDTO>(@"Exec Sp_HiredRequests", queryDto.Keyword, queryDto.StartDate, queryDto.EndDate
             );

            return reports.ToList();

        }
        public async Task<List<HireBusDTO>> HireTravelled(HiredTripRequestDTO queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;
            }

            var reports = await _unitOfWork
            .GetDbContext<ApplicationDbContext>()
            .Database.ExecuteSqlToObject<HireBusDTO>(@"Exec Sp_HireTravelled", queryDto.StartDate, queryDto.EndDate, queryDto.Keyword,queryDto.DepartureTerminalId,queryDto.RegistrationNo
            );

            return reports.ToList();
        }
        public async  Task<List<HirePassengerDTO>> GetAllHirePassengers(Guid Id)
        {
            var pass =  from hire in _hirePassRepo.GetAll()
                        where hire.HireBusId == Id
                        select new HirePassengerDTO
                        {
                            Id = hire.Id,
                            Name = hire.Name,
                            PhoneNo = hire.PhoneNo,
                            NokName = hire.NokName,
                            NokPhone = hire.NokPhone,
                            HireBusId = hire.HireBusId
                        };

            return pass.ToList();
        }
        public async Task<List<JourneyChartDto>> JourneyChartReport(JourneyChartQueryDto queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;

            }

            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<JourneyChartDto>(@"Exec Sp_JourneyCharts",  queryDto.StartDate, queryDto.EndDate
             );

            return reports.ToList();
        }

        public async Task<List<JourneyChartDto>> JourneyChartForStateTerminals(JourneyChartQueryDto queryDto)
        {
            if (queryDto.StartDate == null)
            {
                queryDto.StartDate = Clock.Now.Date;
            }
            if (queryDto.EndDate == null)
            {
                queryDto.EndDate = Clock.Now;

            }

            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<JourneyChartDto>(@"Exec Sp_JourneyChartsByState", queryDto.StartDate, queryDto.EndDate, queryDto.StateId
             );

            return reports.ToList();
        }

        public async Task<List<JourneyDetailDisplayDTO>> JourneyChartForTerminals(JourneyChartQueryDto details)
        {
            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<JourneyDetailDisplayDTO>(@"Exec Sp_JourneyChartsByTerminalDetails", details.StartDate,
             details.EndDate, details.DepartureTerminalId, details.DestinationTerminalId, 
             details.JourneyStatus, details.JourneyType);

            return reports.ToList();
        }
        public async Task<List<JourneyDetailDisplayDTO>> JourneyChartsDetailsByState(JourneyChartQueryDto details)
        {
            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<JourneyDetailDisplayDTO>(@"Exec Sp_JourneyChartsDetailsByState", details.StartDate,
             details.EndDate, details.StateId);

            return reports.ToList();
        }

        public async Task<List<SalesReportDTO>> TotalSalesPerState(DateModel date)
        {
            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<SalesReportDTO>(@"Exec sp_SalesInStates", date.StartDate,
             date.EndDate, date.Id);

            return reports.ToList();
        }


        public  Task<SalesSummaryDTO> GetSalesSummary()
        {
            var today = DateTime.Now.Date;
            var currentDate = DateTime.Now;

            var todaysSales = _seatManagementService.GetAll().Where(p => p.BookingStatus == Core.Entities.Enums.BookingStatus.Approved
                    && (p.CreationTime > today && p.CreationTime < currentDate))?.Sum(p => p.Amount);
            var yesterdaysSales = _seatManagementService.GetAll().Where(p => p.BookingStatus == Core.Entities.Enums.BookingStatus.Approved
                    && (p.CreationTime > today.AddDays(-1) && p.CreationTime < currentDate.AddDays(-1)))?.Sum(p => p.Amount);
            var todaysBookings = _seatManagementService.GetAll().Where(p => p.BookingStatus == Core.Entities.Enums.BookingStatus.Approved
                     && (p.CreationTime > today && p.CreationTime < currentDate))?.Count();
            var summary =  new SalesSummaryDTO
            {
                TodaysSales = todaysSales,
                LastSales = yesterdaysSales,
                TodaysBookings = todaysBookings
            };
           return Task.FromResult(summary);
        }
        public Task<BookingSummaryDto> GetBookingSummary()
        {
            var today = DateTime.Now.Date;
            var currentDate = DateTime.Now;

            var onlineBookings = _seatManagementService.GetAll().Where(p => p.BookingType == Core.Entities.Enums.BookingTypes.Online
                    && (p.CreationTime > today && p.CreationTime < currentDate))?.Count();
            var terminalBookings = _seatManagementService.GetAll().Where(p => p.BookingType == Core.Entities.Enums.BookingTypes.Terminal
                    && (p.CreationTime > today && p.CreationTime < currentDate))?.Count();
            var advancedBooking = _seatManagementService.GetAll().Where(p => p.BookingType == Core.Entities.Enums.BookingTypes.Advanced
                 && (p.CreationTime > today && p.CreationTime < currentDate))?.Count();

            var summary = new BookingSummaryDto
            {
                OnlineChannelCount = onlineBookings,
                TerminalBookingCount = terminalBookings,
                AdvancedBookingCount = advancedBooking
            };
            return Task.FromResult(summary);
        }

        public async Task<List<SalesReportDTO>> TotalTerminalSalesInState(DateModel date)
        {
            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<SalesReportDTO>(@"Exec sp_SalesByTerminalInState", date.StartDate, date.EndDate, date.Id);

            return reports.ToList();
        }

        public async Task<List<SalesReportDTO>> TotalTerminalSalesSummary(DateModel date)
        {
            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<SalesReportDTO>(@"Exec sp_SalesInTerminal", date.StartDate, date.EndDate, date.BookingType, date.Id);

            return reports.ToList();
        }

        public async Task<List<SalesReportDTO>> TotalRevenuePerState(DateModel date)
        {
            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<SalesReportDTO>(@"Exec sp_RevenueInStates", date.StartDate,
             date.EndDate, date.Id);

            return reports.ToList();
        }

        public async Task<List<SalesReportDTO>> TotalTerminalRevenueInState(DateModel date)
        {
            var reports = await _unitOfWork
            .GetDbContext<ApplicationDbContext>()
            .Database.ExecuteSqlToObject<SalesReportDTO>(@"Exec sp_RevenueByTerminalInState", date.StartDate, date.EndDate, date.Id);

            return reports.ToList();
        }

        public async Task<List<SalesReportDTO>> TotalTerminalRevenueSummary(DateModel date)
        {
            var reports = await _unitOfWork
            .GetDbContext<ApplicationDbContext>()
            .Database.ExecuteSqlToObject<SalesReportDTO>(@"Exec sp_RevenueInTerminal", date.StartDate, date.EndDate, date.BookingType, date.Id);

            return reports.ToList();
        }

        public async Task<OperationReportDTO> GetAllOperationReports()
        {
          
            var totalbus = _vehicleService.GetAll().Count();
            var libmotbus = _vehicleService.GetAll().Where(x => x.FranchizeId == 7).Count();
            var franchisebus = _vehicleService.GetAll().Where(x => x.FranchizeId != null && x.FranchizeId != 7).Count();
            var Accidentedbus = _vehicleService.GetAll().Where(x => x.Status == VehicleStatus.Accidented).Count();
            var Workshopbuses = _vehicleService.GetAll().Where(x => x.Status == VehicleStatus.InWorkshop).Count();
            var MTUbuses = _vehicleService.GetAll().Where(x => x.Status == VehicleStatus.BrokenDown).Count();
            var Idlebuses = _vehicleService.GetAll().Where(x => x.Status == VehicleStatus.Idle).Count();
            var Transitbus = _vehicleService.GetAll().Where(x => x.Status == VehicleStatus.InTransit).Count();
            var Onsalesbus = _vehicleService.GetAll().Where(x => x.Status == VehicleStatus.OnSales).Count();

            // Fetching buses with no bus Status 
            var Statuslessbus = _vehicleService.GetAll().Where(v => v.Status != VehicleStatus.Accidented && v.Status != VehicleStatus.InWorkshop
            && v.Status != VehicleStatus.BrokenDown && v.Status != VehicleStatus.Idle && v.Status != VehicleStatus.InTransit && v.Status != VehicleStatus.OnSales).Count();

            //AllBusInfob = await GetSpJDash();

            //var lftovr = await VehiclesRemainingInTerminal(1);

            //fetching for west incoming/outgoing journey bus count using type
            int AllWestterminal = 1;
            int AllEastterminal = 2;
            var WestIncomingJourneyC = 0;
            var WestOutgoingJourneyCt = 0;
            var EastIncomingJourneyC = 0;
            var EastOutgoingJourneyCt = 0;
            var journy = await DashJourneyChartForStateTerminals();

            foreach (var terminal in journy.ToList())
            {
                WestIncomingJourneyC += terminal.TotalIncomingCount;
                WestOutgoingJourneyCt += terminal.TotalOutgoingCount;
            }


            //new OperationReportDTO
            var AllBusInfo = new OperationReportDTO
            {
                Totalbuscount = totalbus,
                Librabuscount = libmotbus,
                Franchisedbuscount = franchisebus,
                Accidentedbuscount = Accidentedbus == 0 ? 0 : Accidentedbus,
                Workshopbuscount = Workshopbuses,
                Mtubuscount = MTUbuses,
                UnusedBuses = Idlebuses,
                Westleftoverbuses = 0,
                WestIncomingJourney = WestIncomingJourneyC,
                WestOutgoingJourney = WestOutgoingJourneyCt,
                EastIncomingJourney = 0,
                EastOutgoingJourney = 0,
                NotAcountedFor = MTUbuses,
                TotalAccountedfor = MTUbuses,
                BusIntransit = Transitbus,
                SoldOutBuses = Onsalesbus,
                NoStatusBuses = Statuslessbus
            };
            return AllBusInfo;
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

        public async Task<List<JourneyChartDto>> DashJourneyChartForStateTerminals()
        {
            int AllWestterminal = 1;
            int AllEastterminal = 2;
            var WestIncomingJourneyC = 0;
            var WestOutgoingJourneyCt = 0;
            var EastIncomingJourneyC = 0;
            var EastOutgoingJourneyCt = 0;

            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<JourneyChartDto>(@"Exec Sp_DashboardJourneyChartsByState", Clock.Now.Date, Clock.Now, AllWestterminal
             );

            return reports.ToList();
        }


    }
}
