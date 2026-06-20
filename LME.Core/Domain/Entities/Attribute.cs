using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class Attributes : FullAuditedEntity
    {
        public string AttributeName { get; set; }
        public string AttributeDescription { get; set; }
    }
}
