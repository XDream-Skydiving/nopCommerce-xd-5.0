using System.ComponentModel;

namespace Nop.Plugin.Misc.RigManagement.Enums
{
    public enum OwnerType : byte
    {
        [Description("XDream")]
        XDream = 0,

		//[Description("Service")]
		//Service = 1,

		[Description("Customer")]
		Customer = 2

	}
}