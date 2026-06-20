using LME.Core.Common.Enums;
using LME.Core.Common.Extensions;
using System;
using System.ComponentModel.DataAnnotations;

namespace LME.Core.Domain.DataTransferObjects
{
    public class VehicleTripRouteSearchDTO
    {
        public TripType TripType { get; set; }

        [Required, Display(Name = "Departure Terminal")]
        public int DepartureTerminalId { get; set; }

        [Required, Display(Name = "Destination Terminal")]
        public int DestinationTerminalId { get; set; }

        [Required, Display(Name = "Departure Date")]
        public DateTime DepartureDate { get; set; }

        [RequiredIf(nameof(TripType), TripType.Return), Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }

        public int NumberOfAdults { get; set; }
        public int NumberOfChildren { get; set; }
        public string BookingReferenceCode { get; set; }
        public int MappedClient { get; set; }
    }

    public class VehicleTripSearchDTO
    {
        public TripType TripType { get; set; }

        [Required, Display(Name = "Departure Terminal")]
        public int DepartureId { get; set; }

        [Required, Display(Name = "Destination Terminal")]
        public int DestinationId { get; set; }

        [Required, Display(Name = "Departure Date")]
        public DateTime DepartureDate { get; set; }

        [RequiredIf(nameof(TripType), TripType.Return), Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }

        public int NumberOfAdults { get; set; }
        public int NumberOfChildren { get; set; }
        public string BookingReferenceCode { get; set; }
    }
}
