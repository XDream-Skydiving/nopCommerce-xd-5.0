namespace Nop.Plugin.Misc.RigManagement.Entities.RentalsApi
{
    public class IndividualRigRental
    {
        public int RigId { get; set; }
        public string RigImageUrl { get; set; }
        public string RigName { get; set; }
        public int? RigDetails { get; set; }
        public string RigMainCanopy { get; set; }

        public int RigMainCanopySize { get; set; }
        public string RigMainCanopyColours { get; set; }
        public int RentalState { get; set; }
        public bool IsRenting { get; set; }

        public string? RenterInitials { get; set; }
    }
}