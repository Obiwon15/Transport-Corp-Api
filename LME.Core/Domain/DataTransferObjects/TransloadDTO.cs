using LME.Core.Entities.Enums;
using System;

namespace LME.Core.Domain.DataTransferObjects
{
    public class TransloadDTO
    {
        public Guid JourneyManagementId { get; set; }
        public Guid VehicleTripRegistrationId { get; set; }
        public string PilotCode { get; set; }
        public decimal? Amount { get; set; }
        public DateTime JourneyDate { get; set; }
        public VehicleStatus VehicleStatus { get; set; }
        public string TransloadedPilot { get; set; }
        public string TransloadedVehicle { get; set; }
        public string PhysicalBusRegistrationNumber { get; set; }
        public string Email { get; set; }
        public string TransloadedBy { get; set; }
        public string NewPilot { get; set; }
        public string NewVehicle { get; set; }
        public JourneyType TransloadedJourneyType { get; set; }
        public JourneyType NewJourneyType { get; set; }
        public string Route { get; set; }
        public string NewPilots { get; set; }
        public string TransloadedPilots { get; set; }
        public int TransloadTerminal { get; set; }
        public decimal? NewDriverFee { get; set; }
    }
}