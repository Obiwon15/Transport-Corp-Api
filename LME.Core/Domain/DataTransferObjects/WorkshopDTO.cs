using LME.Core.Entities.Enums;
using System;

namespace LME.Core.Domain.DataTransferObjects
{
    public class WorkshopDTO
    {
        public DateTime CreationTime { get; set; }
        public long? CreatorUserId { get; set; }
        public long? DeleterUserId { get; set; }
        public DateTime? DeletionTime { get; set; }
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? LastModificationTime { get; set; }
        public long? LastModifierUserId { get; set; }
        //
        public VehicleStatus VehicleStatus { get; set; }
        public int VehicleId { get; set; }
        public int VehicleLocationId { get; set; }
        public int WorkshopLocationId { get; set; }
        public bool WorkshopStatus { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? ReleaseUserId { get; set; }
        public string WorkshopNote { get; set; }
        public string ReleaseNote { get; set; }
        public int? ReleaseLocationId { get; set; }
    }
}
