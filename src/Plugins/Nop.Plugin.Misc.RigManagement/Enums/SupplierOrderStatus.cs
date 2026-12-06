using System.ComponentModel;

namespace Nop.Plugin.Misc.RigManagement.Enums
{
    public enum SupplierOrderStatus : int
    {
        [Description("Planned")]
        Planned = 0,
        [Description("In Production")]
        InProduction = 1,
        [Description("Complete - Awaiting Payment")]
        CompleteAwaitingPayment = 2,
        [Description("Complete")]
        Complete = 3
    }
}