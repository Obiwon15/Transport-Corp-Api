using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class AgentWallet : FullAuditedEntity
    {
        public int AgentId { get; set; }
        public decimal Amount { get; set; }
    }
}
