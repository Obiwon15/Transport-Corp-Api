using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class OperationReportDTO
    {
        public int? Totalbuscount { get; set; }
        public int? Librabuscount { get; set; }
        public int? Franchisedbuscount { get; set; }
        public int? Accidentedbuscount { get; set; }
        public int? Workshopbuscount { get; set; }
        public int? Mtubuscount { get; set; }
        public int? WestIncomingJourney { get; set; }
        public int? WestOutgoingJourney { get; set; }
        public int? EastIncomingJourney { get; set; }
        public int? EastOutgoingJourney { get; set; }
        public int? Westleftoverbuses { get; set; }
        public int? UnusedBuses { get; set; }
        public int? TotalAccountedfor { get; set; }
        public int? NotAcountedFor { get; set; }

        public int? BusIntransit { get; set; }

        public int? SoldOutBuses { get; set; }
        public int? NoStatusBuses { get; set; }



    }
}
