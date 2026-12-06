using System.ComponentModel;

namespace Nop.Plugin.Misc.RigManagement.Enums
{
    public enum RenewalType : int
    {
        [Description("Weekly")]
        Weekly = 0,
        [Description("Monthly")]
        Monthly = 1,
        [Description("Quarterly")]
        Quarterly = 3
    }
}