using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities.Common;
using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class AgentApplicant: FullAuditedEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string NextOfKin { get; set; }
        public string Username { get; set; }
        public string NextOfKinPhone { get; set; }
        public Gender Gender { get; set; }
        public bool IsActive { get; set; }
        public DateTime? TransactionDate { get; set; }
        public AgentStatus AgentStatus { get; set; }
    }
}
