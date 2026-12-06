using Nop.Plugin.Misc.RigManagement.Domain;
using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Entities.RentalsApi
{
    public class MyAccountResponse
    {
        public bool Success { get; set; }
        public int RigRentalTickets { get; set; }
        public int TotalRigRentals { get; set; }
        public int TotalCompletedPackjobs { get; set; }
        public decimal PackjobBalance { get; set; }
        public List<RentalTransactions> RentalTransactions { get; set; }
    }
}