using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Exceptions;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LME.Core.Entities;
using LME.Core.Entities.Enums;

namespace LME.Business.Services
{
    public interface IHirePassengerService {
        Task AddPassenger(HirePassengerDTO passenger);
        Task UpdatePassenger(HirePassengerDTO passenger);
        Task<List<HirePassengerDTO>> GetHireDetailsByHireId(Guid id);
        Task<HirePassengerDTO> GetHirePassengerId(int id);
        Task<HireManifestViewModel> Printmanifest(Guid id, string userEmail);
        Task DeletePassenger(int id);
    }

    public class HirePassengerService : IHirePassengerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<HirePassenger> _repo;
        private readonly IServiceHelper _serviceHelper;
        private readonly IRepository<JourneyManagement, Guid> _juryRepo;
        private readonly IRepository<HireBus, Guid> _hireRepo;
        private readonly IRepository<Vehicle> _vhclRepo;
        private readonly IRepository<VehicleModel> _vchlModeRepo;
        private readonly IRepository<Driver> _drvRepo;
        private readonly IJourneyManagementService _journey;
        public HirePassengerService(IServiceHelper serviceHelper, IRepository<HirePassenger> repo, IUnitOfWork unitOfWork,
            IRepository<JourneyManagement, Guid> juryRepo, IRepository<HireBus, Guid> hireRepo, IRepository<Vehicle> vhclRepo,
            IRepository<VehicleModel> vchlModeRepo, IRepository<Driver> drvRepo, IJourneyManagementService journey)
        {
            _unitOfWork = unitOfWork;
            _serviceHelper = serviceHelper;
            _repo = repo;
            _juryRepo = juryRepo;
            _hireRepo = hireRepo;
            _vhclRepo = vhclRepo;
            _vchlModeRepo = vchlModeRepo;
            _drvRepo = drvRepo;
            _journey = journey;
        }
        public async Task AddPassenger(HirePassengerDTO passengers)
        {
            if (passengers == null)
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.NULL_ENTRY_REJECTED);

            var pass = new HirePassenger
            {
                Name = passengers.Name,
                PhoneNo = passengers.PhoneNo,
                NokName = passengers.NokName,
                NokPhone = passengers.NokPhone,
                HireBusId = passengers.HireBusId
            };

            _repo.Insert(pass);

            _unitOfWork.SaveChanges();
        }

        public async Task DeletePassenger(int id)
        {
            var passenger = await _repo.GetAsync(id);

            if (passenger == null)
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.NULL_ENTRY_REJECTED);

            await _repo.DeleteAsync(passenger);
            _unitOfWork.SaveChanges();
        }

        public Task<List<HirePassengerDTO>> GetHireDetailsByHireId(Guid id)
        {
            var hiredbuses = from hire in _repo.GetAll()
                             where hire.HireBusId == id
                             select new HirePassengerDTO
                             {
                                 Id = hire.Id,
                                 Name = hire.Name,
                                 PhoneNo = hire.PhoneNo,
                                 NokName = hire.NokName,
                                 NokPhone = hire.NokPhone
                             };
            return hiredbuses.ToListAsync();
        }

        public async Task<HirePassengerDTO> GetHirePassengerId(int id)
        {
            var passenger = await _repo.GetAsync(id);

            return new HirePassengerDTO {
                Id = passenger.Id,
                Name = passenger.Name,
                PhoneNo = passenger.PhoneNo,
                NokName = passenger.NokName,
                NokPhone = passenger.NokPhone,
                HireBusId = passenger.HireBusId
            };
        }

        public bool IfExist(Guid id)
        {
            var exist = from hire in _juryRepo.GetAll()
                        where hire.VehicleTripRegistrationId == id
                        select new JourneyManagement
                        {
                            Id = hire.Id
                        };

            return exist.FirstOrDefault() == null ? false : true;
        }
        public async Task<HireManifestViewModel> Printmanifest(Guid id, string userEmail)
        {
            //here you are to get the view model for hire bus save to journeymanagement and get all details for hiremanifest
            var hireDetails = await _hireRepo.GetAsync(id);

            var jurId = new Guid();
            //id, VehicleTripRegistrationId,JourneyDate, DispatchFee, CaptainFee, LoaderFee, JourneyStatus, JourneyType, CaptainTripStatus 
            
            if (!IfExist(hireDetails.VehicleTripRegistrationId))
            {
                var journeydetails = new JourneyManagement
                {
                    VehicleTripRegistrationId = hireDetails.VehicleTripRegistrationId,
                    JourneyDate = DateTime.Now,
                    JourneyStatus = JourneyStatus.InTransit,
                    JourneyType = JourneyType.Hire,
                    ApprovedBy = userEmail,
                    CaptainFee = 0,
                    LoaderFee = 0,
                    CaptainTripStatus = 0
                };
                //await _journey.AddJourneyManagementFromManifest(hireDetails.Id, JourneyType.Hire);

                jurId = await _juryRepo.InsertAndGetIdAsync(journeydetails);
            }
            hireDetails.IsManifestPrinted = true;
            _hireRepo.Update(hireDetails);

            _unitOfWork.SaveChanges();


            var hiredpassengers = from hire in _repo.GetAll()
                             where hire.HireBusId == id
                             select new HirePassengerDTO
                             {
                                 Id= hire.Id,
                                 Name = hire.Name,
                                 PhoneNo = hire.PhoneNo,
                                 NokName = hire.NokName,
                                 NokPhone = hire.NokPhone
                             };

            var vehicle = await _vhclRepo.GetAsync(hireDetails.VehicleId);
            var vehiclemodel = await _vchlModeRepo.GetAsync(vehicle.VehicleModelId);
            var driver = await _drvRepo.GetAsync(vehicle.DriverId ?? default(int));

            return new HireManifestViewModel
            {
                NumberOfSeats = vehiclemodel.NumberOfSeats,
                DepartureDate = hireDetails.DepartureDate,
                HireTripRegistrationId = hireDetails.Id,
                //JourneyManagementId = jurId,
                DriverCode = hireDetails.DriverCode,
                Route = hireDetails.DepartureAddress + " ==> " + hireDetails.DestinationAddress,
                VehicleModel = vehiclemodel.Name,
                BusRegistrationNumber = vehicle.RegistrationNumber,
                Passengers = await hiredpassengers.ToListAsync(),
                printedBy = userEmail,
                DriverName = driver.Name
            };
        }

        public async Task UpdatePassenger(HirePassengerDTO passenger)
        {
            var passengerd = await _repo.GetAsync(passenger.Id);
            
            if(passengerd == null)
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.NULL_ENTRY_REJECTED);

            passengerd.Name = passenger.Name;
            passengerd.PhoneNo = passenger.PhoneNo;
            passengerd.NokName = passenger.NokName;
            passengerd.NokPhone = passenger.NokPhone;

            _repo.Update(passengerd);

            _unitOfWork.SaveChanges();
        }
    }
}
