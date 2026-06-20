using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class CompanyInfoDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string ContactPerson { get; set; }
        public string ContactName { get; set; }
        public DateTime PilotPayrollDate { get; set; }
        public decimal transportVat { get; set; }
        public string BranchedFrom { get; set; }
        public int Days { get; set; }
    }
}
