using Nop.Web.Framework.Models;
using System;

namespace Nop.Plugin.Misc.RigManagement.Models.Reports
{
    public partial record RentalDepositModel : BaseNopEntityModel 
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        public decimal DepositAmount { get; set; }

        public int? DepositOrderId { get; set; }

        public DateTime? DepositPlacedDate { get; set; }

        public DateTime? RentalReturnDate { get; set; }

        public int? DaysSinceReturn { get; set; }

        public decimal? DepositOrderRefundedAmount { get; set; }

    }
}