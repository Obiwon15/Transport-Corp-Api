using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class Departments : FullAuditedEntity
    {
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }
}
