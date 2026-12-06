using Nop.Core;
using Nop.Plugin.Misc.RigManagement.Entities;

namespace Nop.Plugin.Misc.RigManagement.Models
{
    public class ViewRigComponentsModel
    {
        public int? ComponentType { get; set; }
        public string ModelName { get; set; }
        public string Size { get; set; }

        public string Accessories { get; set; }

        public string Supplier { get; set; }
        public string WebSaleListed { get; set; }
        public string WebRentListed { get; set; }
        public string GoDirectlyToSN { get; set; }
        public IPagedList<MinimalRigComponent> RigComponents { get; set; }
        public int? OwnerType { get; set; }
        public string SupplierOrderStatus { get; set; }

        public string NextMaintenance { get; set; }
        public string Recieved { get; set; }
        public string Sold { get; set; }

        public string Deleted { get; set; }
        public string Serviceable { get; set; }

        public string CurrentRig { get; set; }
    }
}