using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities;
using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class InventoryTracker : FullAuditedEntity
    {
        public int CompanyId { get; set; }
        public int IncreasedQuantity { get; set; }
        public int InventoryId { get; set; }
        public string IncreasedBy { get; set; }
        public decimal NewPrice { get; set; }
        [NotMapped]
        public string ItemName { get; set; }
    }
}
