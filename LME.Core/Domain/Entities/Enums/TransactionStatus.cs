using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.Entities.Enums
{
    public enum TransactionStatus
    {
        Captured = 0,
        Verified = 1,
        Approved = 2,
        Default = 3,
        Others = 4
    }
}
