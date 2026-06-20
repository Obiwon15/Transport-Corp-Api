using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class AgentTransactionDTO
    {
        public int AgentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? TransactionTime { get; set; }
        public TransactionType TransactionTypes { get; set; }
        public string Transaction { get; set; }
        public decimal WalletBalance { get; set; }
        public string BookingReferenceCode { get; set; }
    }
}
