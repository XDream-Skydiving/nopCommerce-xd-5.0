using Nop.Web.Framework.Mvc.ModelBinding;
using System;

namespace Nop.Plugin.Misc.RigManagement.Models
{
    public class AddRigModel
    {
        [NopResourceDisplayName("plugins.rigmanagement.rigname")]
        public string RigName { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.reserveduedate")]
        public DateTime? RepackDueDate { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.longrentlisted")]
        public bool RentListed { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.forsale")]
        public bool WebSaleList { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.storeproductid")]
        public int? WebListedProductId { get; set; } = null;

        [NopResourceDisplayName("plugins.rigmanagement.webpriceoverride")]
        public decimal? WebListedPriceOverride { get; set; } = null;
        [NopResourceDisplayName("plugins.rigmanagement.rentalcustomercanpurchase")]
        public bool AvailableToRentalCustomerForPurchase { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.notes")]
        public string Notes { get; set; }

        [NopResourceDisplayName("plugins.rigmanagement.owner")]
        public int OwnerType { get; set; }
    }
}