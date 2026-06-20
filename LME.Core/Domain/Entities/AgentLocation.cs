using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class AgentLocation : FullAuditedEntity
    {
        public bool IsActive { get; set; }
        public string Name { get; set; }
    }
}
