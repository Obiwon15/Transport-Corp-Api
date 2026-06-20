using LME.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class AgentCommissionDTO
    {
        public int Id { get; set; }
        public decimal Value { get; set; }
        public decimal Discount { get; set; }
        public int AgentId { get; set; }
        public string AgentName { get; set; }
        public Agent Agent { get; set; }
    }
}
