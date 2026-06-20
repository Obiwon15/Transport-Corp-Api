using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class VendorTypes : FullAuditedEntity
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public string VendorTypeDescription { get; set; }
        public string  CreditorsControlAccount { get; set; }
        public string CurrencyExchangeGainOrLossAccount { get; set; }
        public string DiscountsAccount { get; set; }
        public string DiscountRate { get; set; }
    }
}
