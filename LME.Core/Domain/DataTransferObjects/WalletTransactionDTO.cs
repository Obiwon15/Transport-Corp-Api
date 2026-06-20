using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class WalletTransactionDTO
    {
        public TransactionType TransactionType { get; set; }
        public string TransType { get; set; }
        public Guid TransactionSourceId { get; set; }
        public string UserId { get; set; }
        public decimal TransactionAmount { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal LineBalance { get; set; }
        public int WalletId { get; set; }
        public virtual Wallet Wallet { get; set; }
        public string TransDescription { get; set; }
        public int DriverId { get; set; }
        public string PayTypeDes { get; set; }
        public PayTypeDescription PayTypeDiscription { get; set; }
        public string DriverName { get; set; }
        public string TransactedBy { get; set; }
        public Guid Id { get; set; }
        public bool IsSum { get; set; }
        public bool IsCaptured { get; set; }
        public bool IsVerified { get; set; }
        public string IsVerifiedBy { get; set; }
        public DateTime? IsVerifiedDate { get; set; }
        public bool IsApproved { get; set; }
        public string IsApprovedBy { get; set; }
        public DateTime? IsApprovedDate { get; set; }
        public string Code { get; set; }
        public string DriverBankName { get; set; }
        public string DriverBankAccount { get; set; }
        public DateTime CreationTime { get; set; }
        public decimal Balance { get; set; }

        //new column
        public decimal WalletBalance { get; set; }
        public int TenantId { get; set; }
        public string TransCode { get; set; }
        public FareAdjustmentType AmountType { get; set; }
        public int CreatorUserId { get; set; }
    }
}