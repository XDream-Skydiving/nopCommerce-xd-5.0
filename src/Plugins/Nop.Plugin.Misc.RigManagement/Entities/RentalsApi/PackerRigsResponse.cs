using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Entities.RentalsApi
{
    public class PackerRigsResponse
    {
        public bool Success { get; set; }
        public List<IndividualRigRental> Rigs { get; set; }
        public decimal RigPackJobsTicketBalance { get; set; }
    }
}