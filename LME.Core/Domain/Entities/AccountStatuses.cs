using LME.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities
{
    public class AccountStatuses : FullAuditedEntity
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string AccountStatus { get; set; }
        public string AccountStatusDescription { get; set; }
        public int? UserType { get; set; }
    }
}
