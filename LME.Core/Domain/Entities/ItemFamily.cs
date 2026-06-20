using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class ItemFamily : FullAuditedEntity
    {
        public string ItemFamilyCode { get; set; }
        public string FamilyDescription { get; set; }
        public string FamilyLongDescription { get; set; }
        public string FamilyPictureURL { get; set; }
        public int CompanyId { get; set; }

        //public ICollection<InventoryItem> InventoryItems { get; set; }
        //public ICollection<ItemCategory> ItemCategories { get; set; }
    }
}
