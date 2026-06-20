using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class DateModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? DriverId { get; set; }
        public int? MechanicId { get; set; }
        public int? VehicleId { get; set; }
        public string CreditType { get; set; }
        public string Keyword { get; set; }
        public BookingTypes BookingType { get; set; }
        public int Id { get; set; }
        public VehicleStatus Status { get; set; }
        public string Code { get; set; }
    }

    public class SearchDTO
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Driver { get; set; }
        public string PhysicalBusRegistrationNumber { get; set; }
        public JourneyStatus Status { get; set; }
        public string Code { get; set; }
        public TransactionStatus TransactionStatus {get;set;}
        public int? DepartureTerminalId { get; set; }
        public Guid Id { get; set; }
    }
    //This is for customer reports
}
