using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities;
using LME.Core.Entities.Common;
using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class Agent : FullAuditedEntity
    {
        public virtual User User { get; set; }
        public int UserId { get; set; }
        //public int AgentCommissionId { get; set; }
        //public virtual AgentCommission AgentCommission { get; set; }
        public virtual AgentLocation AgentLocation { get; set; }
        public int AgentLocationId { get; set; }
        public int RoleId { get; set; }

        //public int MyProperty { get; set; }
        public string CompanyName { get; set; }
        public string NatureOfBusiness { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyPhoneNumber { get; set; }
        public AgentType AgentType { get; set; }

       // public PaymentMethod PaymentMethod { get; set; }
        /*
        Company name
        Nature of business
        Company Address
        Email Address
        Business Phone Number
        Agent Type
         */
    }
}
