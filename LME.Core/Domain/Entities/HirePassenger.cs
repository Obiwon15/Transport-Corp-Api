using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class HirePassenger: FullAuditedEntity
    {
        public string Name { get; set; }
        public string PhoneNo { get; set; }
        public string NokName { get; set; }
        public string NokPhone { get; set; }
        public Guid HireBusId { get; set; }
    }
}
