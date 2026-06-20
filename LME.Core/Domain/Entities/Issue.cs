using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class Issue : FullAuditedEntity
    {
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public int DepartmentId { get; set; }
        [NotMapped]
        public string DepartmentName { get; set; }

    }
}
