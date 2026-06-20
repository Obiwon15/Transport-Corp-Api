using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class PassengerDto
    {
        public string BookingReferenceCode { get; set; }
        public decimal? Amount { get; set; }
        public string FullName { get; set; }
        public Gender Gender { get; set; }
        public string PhoneNumber { get; set; }
        public int SeatNumber { get; set; }
        public string Route { get; set; }
        public BookingTypes BookingType { get; set; }
        public string BookingTyped { get; set; }
        public decimal? Dispatch { get; set; }
        public decimal? Commision { get; set; }
        public decimal? MTU { get; set; }
        public decimal? Transload { get; set; }
        public decimal? VAT { get; set; }
    }
}
