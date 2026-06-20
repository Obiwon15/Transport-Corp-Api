using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
namespace LME.Core.Domain.Extensions
{
    public static class EntityDTOConversionExtension
    {
        #region convert between Attribute & AttributeDTO
        public static Attributes ToEntity(this AttributesDTO model)
        {
            if(model == null) { return null; }
            Attributes response = new Attributes
            { 
                AttributeDescription = model.AttributeDescription,
                AttributeName = model.AttributeName,
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        public static AttributesDTO ToDTO(this Attributes model)
        {
            if (model == null) { return null; }
            AttributesDTO response = new AttributesDTO
            {
                AttributeDescription = model.AttributeDescription,
                AttributeName = model.AttributeName,
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        #endregion

        #region convert between InventoryItem & InventoryItemDTO
        public static InventoryItem ToEntity(this InventoryItemDTO model)
        {
            if (model == null) { return null; }
            InventoryItem response = new InventoryItem
            {
               AllowInventoryTrans = model.AllowInventoryTrans,
               AllowPurchaseTrans = model.AllowPurchaseTrans,
               AllowSalesTrans = model.AllowSalesTrans,
               Average = model.Average,
               AverageCost = model.AverageCost,
               AverageValue = model.AverageValue,
               CreationTime = model.CreationTime,
               CreatorUserId = model.CreatorUserId,
               DeleterUserId = model.DeleterUserId,
               DeletionTime = model.DeletionTime,
               Expected = model.Expected,
               ExpectedCost= model.ExpectedCost,
               ExpectedValue = model.ExpectedValue,
               FIFOCost = model.FIFOCost,
               FIFOFIFOValue = model.FIFOFIFOValue,
               GLItemCOGSAccountId = model.GLItemCOGSAccountId,
               GLItemInventoryAccountId = model.GLItemInventoryAccountId,
               GLItemSalesAccountId = model.GLItemSalesAccountId,
               Id = model.Id,
               IsActive = model.IsActive,
               IsDeleted = model.IsDeleted,
               itemDescription = model.itemDescription,
               IsSerialLotItem = model.IsSerialLotItem,
               //ItemCategory = model.ItemCategory,
               ItemCategoryID = model.ItemCategoryID,
               ItemCode = model.ItemCode,
               ItemColor = model.ItemColor,
               ItemDefaultWarehouseID = model.ItemDefaultWarehouseID,
                ItemDefaultWarehouseBinID = model.ItemDefaultWarehouseBinID,
               ItemFamilyID = model.ItemFamilyID,
               ItemName = model.ItemName,
               ItemPricingCode = model.ItemPricingCode,
               ItemTypeId = model.ItemTypeId,
               ItemUOM = model.ItemUOM,
               ItemUPCCode = model.ItemUPCCode,
               ItemWeight = model.ItemWeight,
               LastModificationTime = model.LastModificationTime,
               LastModifierUserId = model.LastModifierUserId,
               LIFO = model.LIFO,
               LIFOCost = model.LIFOCost,
               LIFOValue = model.LIFOValue,
               PictureURL = model.PictureURL,
               Price = model.Price,
               ReOrderLevel = model.ReOrderLevel,
               ReOrderQty = model.ReOrderQty,
               VendorID = model.VendorID,
               
            };
            return response;
        }
        public static InventoryItemDTO ToDTO(this InventoryItem model)
        {
            if (model == null) { return null; }
            InventoryItemDTO response = new InventoryItemDTO
            {
                AllowInventoryTrans = model.AllowInventoryTrans,
                AllowPurchaseTrans = model.AllowPurchaseTrans,
                AllowSalesTrans = model.AllowSalesTrans,
                Average = model.Average,
                AverageCost = model.AverageCost,
                AverageValue = model.AverageValue,
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Expected = model.Expected,
                ExpectedCost = model.ExpectedCost,
                ExpectedValue = model.ExpectedValue,
                FIFOCost = model.FIFOCost,
                FIFOFIFOValue = model.FIFOFIFOValue,
                GLItemCOGSAccountId = model.GLItemCOGSAccountId,
                GLItemInventoryAccountId = model.GLItemInventoryAccountId,
                GLItemSalesAccountId = model.GLItemSalesAccountId,
                Id = model.Id,
                IsActive = model.IsActive,
                IsDeleted = model.IsDeleted,
                itemDescription = model.itemDescription,
                IsSerialLotItem = model.IsSerialLotItem,
                //ItemCategory = model.ItemCategory,
                ItemCategoryID = model.ItemCategoryID,
                ItemCode = model.ItemCode,
                ItemColor = model.ItemColor,
                ItemDefaultWarehouseID = model.ItemDefaultWarehouseID,
                ItemDefaultWarehouseBinID = model.ItemDefaultWarehouseBinID,
                ItemFamilyID = model.ItemFamilyID,
                ItemName = model.ItemName,
                ItemPricingCode = model.ItemPricingCode,
                ItemTypeId = model.ItemTypeId,
                ItemUOM = model.ItemUOM,
                ItemUPCCode = model.ItemUPCCode,
                ItemWeight = model.ItemWeight,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                LIFO = model.LIFO,
                LIFOCost = model.LIFOCost,
                LIFOValue = model.LIFOValue,
                PictureURL = model.PictureURL,
                Price = model.Price,
                ReOrderLevel = model.ReOrderLevel,
                ReOrderQty = model.ReOrderQty,
                VendorID = model.VendorID,
                
            };
            return response;
        }
        #endregion

        #region convert between ItemCategory & ItemCategoryDTO
        public static ItemCategory ToEntity(this ItemCategoryDTO model)
        {
            if(model == null) { return null; }
            ItemCategory response = new ItemCategory
            {
                CategoryDescription = model.CategoryDescription,
                CategoryLongDescription = model.CategoryLongDescription,
                CategoryName = model.CategoryName,
                CategoryPictureURL = model.CategoryPictureURL,
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                //InventoryItems = model.InventoryItems,
                IsDeleted = model.IsDeleted,
                ItemCategoryCode = model.ItemCategoryCode,
                //ItemFamily = model.ItemFamily,
                ItemFamilyID = model.ItemFamilyID,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        public static ItemCategoryDTO ToDTO(this ItemCategory model)
        {
            if (model == null) { return null; }
            ItemCategoryDTO response = new ItemCategoryDTO
            {
                CategoryDescription = model.CategoryDescription,
                CategoryLongDescription = model.CategoryLongDescription,
                CategoryName = model.CategoryName,
                CategoryPictureURL = model.CategoryPictureURL,
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                //InventoryItems = model.InventoryItems,
                IsDeleted = model.IsDeleted,
                ItemCategoryCode = model.ItemCategoryCode,
                //ItemFamily = model.ItemFamily,
                ItemFamilyID = model.ItemFamilyID,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        #endregion

        #region convert between ItemType & ItemTypeDTO
        public static ItemType ToEntity(this ItemTypeDTO model)
        {
            if(model == null) { return null; }
            ItemType response = new ItemType
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                ItemTypeDescription = model.ItemTypeDescription,
                ItemTypeName = model.ItemTypeName,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        public static ItemTypeDTO ToDTO(this ItemType model)
        {
            if (model == null) { return null; }
            ItemTypeDTO response = new ItemTypeDTO
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                ItemTypeDescription = model.ItemTypeDescription,
                ItemTypeName = model.ItemTypeName,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        #endregion

        #region convert between ItemFamily & ItemFamilyDTO
        public static ItemFamily ToEntity(this ItemFamilyDTO model)
        {
            if(model == null) { return null; }
            ItemFamily response = new ItemFamily
            {
                CreationTime =  model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                FamilyDescription = model.FamilyDescription,
                FamilyLongDescription = model.FamilyLongDescription,
                FamilyPictureURL = model.FamilyPictureURL,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                //ItemCategories = model.ItemCategories,
                ItemFamilyCode = model.ItemFamilyCode,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId
            };
            return response;
        }
        public static ItemFamilyDTO ToDTO(this ItemFamily model)
        {
            if (model == null) { return null; }
            ItemFamilyDTO response = new ItemFamilyDTO
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                FamilyDescription = model.FamilyDescription,
                FamilyLongDescription = model.FamilyLongDescription,
                FamilyPictureURL = model.FamilyPictureURL,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                //ItemCategories = model.ItemCategories,
                ItemFamilyCode = model.ItemFamilyCode,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId
            };
            return response;
        }
        #endregion

        #region convert between Warehouse & WarehouseDTO
        public static Warehouse ToEntity(this WarehouseDTO model)
        {
            if(model == null) { return null; }
            Warehouse response = new Warehouse
            {
                COSControlAccount = model.COSControlAccount,
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsActive = model.IsActive,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                SalesControlAccount = model.SalesControlAccount,
                StockControlAccount = model.StockControlAccount,
                WarehouseAddress1 = model.WarehouseAddress1,
                WarehouseAddress2 = model.WarehouseAddress2,
                WarehouseBins = model.WarehouseBins.ToList().ConvertAll(w => w.ToEntity()),
                WarehouseCity = model.WarehouseCity,
                WarehouseCode = model.WarehouseCode,
                WarehouseEmail = model.WarehouseEmail,
                WarehouseFax = model.WarehouseFax,
                WarehouseName = model.WarehouseName,
                WarehousePhone = model.WarehousePhone,
                WarehouseState = model.WarehouseState,
                WarehouseZip = model.WarehouseZip,
                
            };
            return response;
        }
        public static WarehouseDTO ToDTO(this Warehouse model)
        {
            if (model == null) { return null; }
            WarehouseDTO response = new WarehouseDTO
            {
                COSControlAccount = model.COSControlAccount,
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsActive = model.IsActive,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                SalesControlAccount = model.SalesControlAccount,
                StockControlAccount = model.StockControlAccount,
                WarehouseAddress1 = model.WarehouseAddress1,
                WarehouseAddress2 = model.WarehouseAddress2,
                WarehouseBins = model.WarehouseBins.ToList().ConvertAll(w => w.ToDTO()),
                WarehouseCity = model.WarehouseCity,
                WarehouseCode = model.WarehouseCode,
                WarehouseEmail = model.WarehouseEmail,
                WarehouseFax = model.WarehouseFax,
                WarehouseName = model.WarehouseName,
                WarehousePhone = model.WarehousePhone,
                WarehouseState = model.WarehouseState,
                WarehouseZip = model.WarehouseZip,
                
            };
            return response;
        }
        #endregion

        #region convert between WarehouseBin & WarehouseBinDTO
        public static WarehouseBin ToEntity(this WarehouseBinDTO model)
        {
            if (model == null) { return null; }
            WarehouseBin response = new WarehouseBin
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsActive = model.IsActive,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                MaximumQuantity = model.MaximumQuantity,
                MinimumQuantity = model.MinimumQuantity,
                OverFlowBin = model.OverFlowBin,
                Warehouse = model.Warehouse.ToEntity(),
                WarehouseBinHeight = model.WarehouseBinHeight,
                WarehouseBinIDCode = model.WarehouseBinIDCode,
                WarehouseBinLength = model.WarehouseBinLength,
                WarehouseBinLocation = model.WarehouseBinLocation,
                WarehouseBinName = model.WarehouseBinName,
                WarehouseBinNumber = model.WarehouseBinNumber,
                WarehouseBinType = model.WarehouseBinType,
                WarehouseBinWeight = model.WarehouseBinWeight,
                WarehouseBinWidth = model.WarehouseBinWidth,
                WarehouseBinZone = model.WarehouseBinZone,
                WarehouseID = model.WarehouseID
                

            };
            return response;
        }
        public static WarehouseBinDTO ToDTO(this WarehouseBin model)
        {
            if (model == null) { return null; }
            WarehouseBinDTO response = new WarehouseBinDTO
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsActive = model.IsActive,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                MaximumQuantity = model.MaximumQuantity,
                MinimumQuantity = model.MinimumQuantity,
                OverFlowBin = model.OverFlowBin,
                Warehouse = model.Warehouse.ToDTO(),
                WarehouseBinHeight = model.WarehouseBinHeight,
                WarehouseBinIDCode = model.WarehouseBinIDCode,
                WarehouseBinLength = model.WarehouseBinLength,
                WarehouseBinLocation = model.WarehouseBinLocation,
                WarehouseBinName = model.WarehouseBinName,
                WarehouseBinNumber = model.WarehouseBinNumber,
                WarehouseBinType = model.WarehouseBinType,
                WarehouseBinWeight = model.WarehouseBinWeight,
                WarehouseBinWidth = model.WarehouseBinWidth,
                WarehouseBinZone = model.WarehouseBinZone,
                WarehouseID = model.WarehouseID
                

            };
            return response;
        }
        #endregion

        #region convert between InventoryAdjustmentType & InventoryAdjustmentTypeDTO
        public static InventoryAdjustmentType ToEntity(this InventoryAdjustmentTypeDTO model)
        {
            if(model == null) { return null; }
            InventoryAdjustmentType response = new InventoryAdjustmentType
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                AdjustmentTypeName = model.AdjustmentTypeName,
                AdjustmentTypeDescription = model.AdjustmentTypeDescription,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        public static InventoryAdjustmentTypeDTO ToDTO(this InventoryAdjustmentType model)
        {
            if (model == null) { return null; }
            InventoryAdjustmentTypeDTO response = new InventoryAdjustmentTypeDTO
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                AdjustmentTypeName = model.AdjustmentTypeName,
                AdjustmentTypeDescription = model.AdjustmentTypeDescription,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        #endregion

        #region convert between WarehouseBinType & WarehouseBinTypeDTO
        public static WarehouseBinType ToEntity(this WarehouseBinTypeDTO model)
        {
            if (model == null) { return null; }
            WarehouseBinType response = new WarehouseBinType
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                WarehouseBinTypeName = model.WarehouseBinTypeName,
                WarehouseBinTypeDescription = model.WarehouseBinTypeDescription,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        public static WarehouseBinTypeDTO ToDTO(this WarehouseBinType model)
        {
            if (model == null) { return null; }
            WarehouseBinTypeDTO response = new WarehouseBinTypeDTO
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                WarehouseBinTypeName = model.WarehouseBinTypeName,
                WarehouseBinTypeDescription = model.WarehouseBinTypeDescription,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        #endregion

        #region convert between NextNumber & NextnumberDTO
        public static NextNumber ToEntity(this NextNumberDTO model)
        {
            if (model == null) { return null; }
            var response = new NextNumber
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                NextNumberName = model.NextNumberName,
                NextNumberPrefix = model.NextNumberPrefix,
                NextNumberSeparator = model.NextNumberSeparator,
                NextNumberValue = model.NextNumberValue,
                
            };
            return response;
        }
        public static NextNumberDTO ToDTO(this NextNumber model)
        {
            if (model == null) { return null; }
            var response = new NextNumberDTO
            {
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                NextNumberName = model.NextNumberName,
                NextNumberPrefix = model.NextNumberPrefix,
                NextNumberSeparator = model.NextNumberSeparator,
                NextNumberValue = model.NextNumberValue,

            };
            return response;
        }
        #endregion

        #region convert btw GL Chart of Account Entity & it's DTO
        public static LedgerChartOfAccount ToEntity(this LedgerChartOfAccountDTO model)
        {
            if (model == null) { return null; }
            var response = new LedgerChartOfAccount
            {
                CashFlowType = model.CashFlowType,
                CGLAccountNumber = model.CGLAccountNumber,
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                CurrencyExchangeRate = model.CurrencyExchangeRate,
                CurrencyID = model.CurrencyID,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                GLAccountBalance = model.GLAccountBalance,
                GLAccountBeginningBalance = model.GLAccountBeginningBalance,
                GLAccountDescription = model.GLAccountDescription,
                GLAccountName = model.GLAccountName,
                GLAccountType = model.GLAccountType,
                GLAccountUse = model.GLAccountUse,
                GLBalanceType = model.GLBalanceType,
                GLOtherNotes = model.GLOtherNotes,
                GLReportingAccount = model.GLReportingAccount,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,
                
            };
            return response;
        }
        public static LedgerChartOfAccountDTO ToDTO(this LedgerChartOfAccount model)
        {
            if (model == null) { return null; }
            var response = new LedgerChartOfAccountDTO
            {
                CashFlowType = model.CashFlowType,
                CGLAccountNumber = model.CGLAccountNumber,
                CreationTime = model.CreationTime,
                CreatorUserId = model.CreatorUserId,
                CurrencyExchangeRate = model.CurrencyExchangeRate,
                CurrencyID = model.CurrencyID,
                DeleterUserId = model.DeleterUserId,
                DeletionTime = model.DeletionTime,
                GLAccountBalance = model.GLAccountBalance,
                GLAccountBeginningBalance = model.GLAccountBeginningBalance,
                GLAccountDescription = model.GLAccountDescription,
                GLAccountName = model.GLAccountName,
                GLAccountType = model.GLAccountType,
                GLAccountUse = model.GLAccountUse,
                GLBalanceType = model.GLBalanceType,
                GLOtherNotes = model.GLOtherNotes,
                GLReportingAccount = model.GLReportingAccount,
                Id = model.Id,
                IsDeleted = model.IsDeleted,
                LastModificationTime = model.LastModificationTime,
                LastModifierUserId = model.LastModifierUserId,

            };
            return response;
        }
        #endregion
    }
}