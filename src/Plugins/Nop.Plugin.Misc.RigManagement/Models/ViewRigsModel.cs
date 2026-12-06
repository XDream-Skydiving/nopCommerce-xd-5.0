using Nop.Core;
using Nop.Plugin.Misc.RigManagement.Entities;

namespace Nop.Plugin.Misc.RigManagement.Models
{
    public class ViewRigsModel
    {
        public int? OwnerType { get; set; }

        public string Sold { get; set; }

        public IPagedList<ViewRigsItem> Rigs { get; set; }
    }
}