using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class Inventory : FullAuditedEntity
    {
        public string Code { get; set; }
        public int CompanyId { get; set; }
        [DataType(DataType.Date)]
        public DateTime CaptureDate { get; set; }
        public int ItemID { get; set; }
        [NotMapped]
        public string ItemName { get; set; }
        public int WarehouseID { get; set; }
        [NotMapped]
        public string WarehouseName { get; set; }
        public int WarehouseBinID { get; set; }
        [NotMapped]
        public string WarehouseBinName { get; set; }
        public int VendorID { get; set; }
        [NotMapped]
        public string VendorName { get; set; }
        public int Quantity { get; set; }
        public int Unit { get; set; }
        public decimal Price { get; set; }
        public int QuantityReleased { get; set; }
        public int QuantityInStock { get; set; }
        public decimal VAT { get; set; }
        [NotMapped]
        public int IncreasedQuantity { get; set; }
        [NotMapped]
        public decimal NewPrice { get; set; }

    }
}
