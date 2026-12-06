using Nop.Core.Domain.Customers;
using Nop.Web.Areas.Admin.Models.Customers;
using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Entities
{
    public class PreValidationRigComponentMoveResponse
    {
        public bool Passed { get; set; }
        public string Notification { get; set; }
        public string NotificationLevel { get; set; }
        public int? LatestRigFromAADJumpCount { get; set; }
        public List<CustomerModel> AdminUsers { get; set; }
    }
}