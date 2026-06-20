using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities.Common;
using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class GeneralTransaction : FullAuditedEntity<Guid>
    {
        public TransactionType TransactionType { get; set; }
        public PayTypeDescription PayTypeDiscription { get; set; }
        public decimal TransactionAmount { get; set; }
        public DateTime TransactionDate { get; set; }      
        public string TransactedBy { get; set; }
        public bool IsActive { get; set; }
        public string TransDescription { get; set; }
    }
}
