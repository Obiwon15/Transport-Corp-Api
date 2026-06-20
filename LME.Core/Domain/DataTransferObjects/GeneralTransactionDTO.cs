using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;
using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities.Enums;

namespace LME.Core.Domain.DataTransferObjects
{
    public class GeneralTransactionDTO: FullAuditedEntity<Guid>
    {
        public TransactionType TransactionType { get; set; }
        public string TransType { get; set; }
        public PayTypeDescription PayTypeDiscription { get; set; }
        public string PayType { get; set; }
        public decimal TransactionAmount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactedBy { get; set; }
        public bool IsActive { get; set; }
        public string TransDescription { get; set; }
    }
}
