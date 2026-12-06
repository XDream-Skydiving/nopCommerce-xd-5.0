using Nop.Core;
using Nop.Plugin.Misc.RigManagement.Domain;
using Nop.Plugin.Misc.RigManagement.Entities;
using Nop.Plugin.Misc.RigManagement.Enums;
using Nop.Plugin.Misc.RigManagement.Models.Popups;
using Nop.Web.Framework.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.Misc.RigManagement.Models
{
    public class ViewRigModel
    {
        public int RigId { get; set; }

        [NopResourceDisplayName("plugins.rigmanagement.ownerType")]
        public int OwnerType { get; set; }

        [NopResourceDisplayName("plugins.rigmanagement.rigName")]
        public string RigName { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.repackDueDate")]
        [UIHint("DateNullable")]
        public DateTime? RepackDueDate { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.rentListed")]
        public bool RentListed { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.shortRentListed")]
        public bool ShortRentListed { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.webListedProductId")]
        [UIHint("Int32Nullable")]
        public int? WebListedProductId { get; set; } = null;
        [NopResourceDisplayName("plugins.rigmanagement.webSaleList")]
        public bool WebSaleList { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.webListedPriceOverride")]
        public decimal? WebListedPriceOverride { get; set; } = null;
        [NopResourceDisplayName("plugins.rigmanagement.availableToRentalCustomerForPurchase")]
        public bool AvailableToRentalCustomerForPurchase { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.notes")]
        public string Notes { get; set; }

        public string SaleDescription { get; set; }
        public IPagedList<MinimalRigComponent> RigComponents { get; set; }
        public IPagedList<MinimalRigComponent> UpcomingRigComponents { get; set; }
        public IPagedList<MinimalRigComponent> AvailableRigComponents { get; set; }

        public IPagedList<MinimalRigComponentHistory> ComponentHistory { get; set; }

        public List<ViewCustomerRentalItem> RentalCustomers { get; set; }

        public List<ViewRentalTransactionModel> RentalTransactions { get; set; }
        public int SelectedAvailableRigComponentType { get; set; }

        public RigComponentRigMove LastInspection { get; set; }

        public int RentalsSinceLastInspection { get; set; }

        [NopResourceDisplayName("plugins.rigmanagement.rentalStateId")]
        public int? RentalStateId { get; set; }

        [UIHint("DateNullable")]
        public DateTime? SoldDate { get; set; }
    }

    public class ViewRentalTransactionModel
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public int TransactionState { get; set; }

        public int TransactionType { get; set; }
        public DateTime TransactionStartDate { get; set; }
        public DateTime? TransactionEndDate { get; set; }

    }
}