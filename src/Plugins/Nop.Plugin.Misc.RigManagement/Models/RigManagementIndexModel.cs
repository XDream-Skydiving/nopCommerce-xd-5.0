using Nop.Plugin.Misc.RigManagement.Entities;
using Nop.Web.Framework.Mvc.ModelBinding;
using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Models
{
    public class RigManagementIndexModel
    {
        [NopResourceDisplayName("")]
        public string RigName { get; set; }
        public int TotalRigs { get; set; }
        public int TotalRigComponents { get; set; }
        //public int TotalCompleteRigs { get; set; }

        public int TotalCustomers { get; set; }
        public List<RigOverview> Rigs { get; set; }
    }
}