using LME.Core.Entities.Common;
using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class CompanyInfo : FullAuditedEntity
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string ContactPerson { get; set; }
        public string ContactName { get; set; }
        public DateTime PilotPayrollDate { get; set; }
        public VatTypes VatType { get; set; } 
        public decimal transportVat { get; set; }

        public string BranchedFrom { get; set; }
        public bool IsParentCompany { get; set; }
        public DateTime? IsParentDate { get; set; }
        public int Days { get; set; }

    }
}
