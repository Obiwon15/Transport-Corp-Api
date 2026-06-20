using LME.Core.Entities.Common;
using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class AgentTransaction : FullAuditedEntity
    {
        public int AgentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public TransactionType TransactionTypes { get; set; }
        public string BookingReferenceCode { get; set; }
    }
}
