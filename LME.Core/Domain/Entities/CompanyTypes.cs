using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class CompanyTypes : FullAuditedEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

    }
}
