using System.ComponentModel;

namespace Nop.Plugin.Misc.RigManagement.Enums
{
    public enum ComponentType : int
    {
        [Description("Container")]
        Container = 0,
        [Description("Reserve Canopy")]
        ReserveCanopy = 1,
        [Description("Main Canopy")]
        MainCanopy = 2,
        [Description("AAD")]
        AAD = 3,
        [Description("Accessory")]
        Accessory = 4
    }
}