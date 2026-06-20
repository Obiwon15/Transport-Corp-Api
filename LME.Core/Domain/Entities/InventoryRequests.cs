using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities;
using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class InventoryRequests : FullAuditedEntity
    {
        public int CompanyId { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime ApprovedDate { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime VerifiedDate { get; set; }
        public DateTime CancelledDate { get; set; }
        public string ReferenceNumber { get; set; }
        public int WarehouseID { get; set; }
        [NotMapped]
        public string WarehouseName { get; set; }
        public int WarehouseBinID { get; set; }
        [NotMapped]
        public string WarehouseBinName { get; set; }
        public int DriverID { get; set; }
        [NotMapped]
        public string DriverName { get; set; }
        public int VehicleRegID { get; set; }
        [NotMapped]
        public string VehicleRegName { get; set; }
        public int ItemID { get; set; }
        [NotMapped]
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public int Unit { get; set; }
        public decimal Price { get; set; }
        public int DepartmentID { get; set; }
        [NotMapped]
        public string DepartmentName { get; set; }
        public string RequestedBy { get; set; }
        public bool isCaptured { get; set; }
        public bool isVerified { get; set; }
        public bool isApproved { get; set; }
        public bool isIssued { get; set; }
        public bool IsCancelled { get; set; }
        public int IssueId { get; set; }
        [NotMapped]
        public string IssueName { get; set; }

        public int QuantityReleased { get; set; }
        public int QuantityInStock { get; set; }
        public string RequesterEmail { get; set; }

        public int MechanicID { get; set; }
        [NotMapped]
        public string MechanicName { get; set; }

        public int? ItemTwoID { get; set; }
        [NotMapped]
        public string ItemTwoName { get; set; }

        public int? ItemThreeID { get; set; }
        [NotMapped]
        public string ItemThreeName { get; set; }

        public int? ItemFourID { get; set; }
        [NotMapped]
        public string ItemFourName { get; set; }

        public string CreditType { get; set; }
        public string Note { get; set; }
        public string VerifiedBy { get; set; }
        public string ApprovedBy { get; set; }
        public string PaymentApprovalBy { get; set; }
        public string IssuedBy { get; set; }
        public string CancelledBy { get; set; }
        //public CompanyTypes CompanyType { get; set; }
        public int TerminalId { get; set; }
        [NotMapped]
        public string TerminalName { get; set; }
        public int? CompanyTypeID { get; set; }
        [NotMapped]
        public string CompanyTypeName { get; set; }
        public bool DebitCaptured { get; set; }

    }
}