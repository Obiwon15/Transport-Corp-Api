using LME.Core.Domain.Entities;
using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class AgentDTO
    {
        public int Id { get; set; }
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
        public string Genders { get; set; }
        public virtual User User { get; set; }
        public string RoleName { get; set; }
        public int RoleId { get; set; }
        public int UserId { get; set; }
        public int AgentCommissionId { get; set; }
        public virtual AgentCommissionDTO AgentCommission { get; set; }
        public virtual AgentLocationDTO AgentLocation { get; set; }
        public int AgentLocationId { get; set; }
        public bool IsActive { get; set; }
        public DateTime? TransactionDate { get; set; }
        public DateTime CreationTime { get; set; }
        public AgentStatus AgentStatus { get; set; }
        public string AgentStatusText { get; set; }
        public string BookingReferenceCode { get; set; }
        public decimal Commission { get; set; }
        public int NoOfBookings { get; set; }
        public string AgentDetails { get; set; }
        public string CompanyName { get; set; }
        public string NatureOfBusiness { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyPhoneNumber { get; set; }
        public AgentType AgentType { get; set; }

        
    }
}
