using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class AgentCommission : FullAuditedEntity
    {
        public decimal Value { get; set; }
        public decimal Discount { get; set; }
        public int AgentId { get; set; }
        public Agent Agent { get; set; }

    }
}
