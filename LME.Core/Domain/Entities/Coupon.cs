using LME.Core.Entities.Common;
using LME.Core.Entities.Enums;
using System;

namespace LME.Core.Entities
{
    public class Coupon : AuditedEntity<Guid>
    {
        public string CouponCode { get; set; }
        public decimal CouponValue { get; set; }
        public CouponType CouponType { get; set; }
        public bool Validity { get; set; }
        public DurationType DurationType { get; set; }
        public int Duration { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? StartDate { get; set; }  //// New field
        public DateTime? EndDate { get; set; }    //// New field
        public DateTime? DateUsed { get; set; }
        public Decimal CouponValueLimit { get; set; }  //// New field
        public bool IsUsed { get; set; }
        public int TerminalId { get; set; }  /// New field
        public int UserId { get; set; }   /// New field
        public string reference { get; set; }

    }
}