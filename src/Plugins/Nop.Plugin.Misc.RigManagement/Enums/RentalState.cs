using System.ComponentModel;

namespace Nop.Plugin.Misc.RigManagement.Enums
{
    public enum RentalState : byte
    {
        [Description("Available - Packed")]
        AvailablePacked = 0,
        [Description("Unavailable - In Air")]
        UnavailableInAir = 1,
        [Description("Unavailable - Awaiting Packing")]
        UnavailableAwaitingPacking = 2,
        [Description("Unavailable - Packing")]
        UnavailablePacking = 3,
        [Description("Unavaiable - Out of Service")]
        UnavailableOutOfService = 4
    }
}
