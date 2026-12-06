using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Entities.RentalsApi
{
    public class JumperRigsResponse
    {
        public bool Success { get; set; }
        public List<IndividualRigRental> Rigs { get; set; }
        public int RigRentalTickets { get; set; }
    }
}