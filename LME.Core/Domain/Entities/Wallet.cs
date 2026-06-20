using LME.Core.Entities.Common;
using System;

namespace LME.Core.Entities
{
    public class Wallet : FullAuditedEntity
    {
        public string WalletNumber { get; set; }
        public decimal Balance { get; set; }
        public string UserType { get; set; }
        public string UserId { get; set; }
        public bool IsReset { get; set; }
        public string UpdatedBy { get; set; }
        public decimal OldBalance { get; set; }
        public DateTime? WalletLastUpdated { get; set; }
        public DateTime? LastResetDate { get; set; }
        public int TenantId { get; set; }
    }
}