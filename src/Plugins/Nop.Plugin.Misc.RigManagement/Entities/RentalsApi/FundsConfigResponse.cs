using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Entities.RentalsApi
{
    public class FundsConfigResponse
    {
        public bool Success { get; set; }
        public List<FundsConfigItem> FundsConfigItems { get; set; }
    }

    public class FundsConfigItem
    {
        public int TicketCount { get; set; }
        public decimal VendorFee { get; set; }
        public decimal ApplicationFee { get; set; }
        public decimal TotalAmount { get; set; }
    }
}