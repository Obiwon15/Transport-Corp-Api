using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class AgentApplicantDTO
    {
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string NextOfKin { get; set; }
        public string Username { get; set; }
        public string ReferralCode { get; set; }
        public string NextOfKinPhone { get; set; }
        public string AgentLocationName { get; set; }
        public Gender Gender { get; set; }
        public int AgentLocationId { get; set; }
    }
}
