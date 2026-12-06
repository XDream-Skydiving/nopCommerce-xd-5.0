using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;

namespace Nop.Plugin.Misc.RigManagement.Entities
{
    public  class ViewRigComponentsTable
    {
        public IPagedList<MinimalRigComponent> RigComponents { get; set; }

        public string TableId { get; set; }

        public bool ShowComponentTypeFilter { get; set; }

        public int SelectedAvailableRigComponentType { get; set; }

        public int RigId { get; set; }

        public string RigName { get; set; }

    }
}
