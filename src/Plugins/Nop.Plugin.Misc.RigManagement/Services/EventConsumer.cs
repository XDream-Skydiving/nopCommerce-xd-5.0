using Nop.Services.Plugins;
using Nop.Services.Security;
using Nop.Web.Framework.Events;
using Nop.Web.Framework.Menu;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Services
{
    public class EventConsumer : BaseAdminMenuCreatedEventConsumer
    {
        public EventConsumer(IPluginManager<IPlugin> pluginManager) : base(pluginManager)
        {
        }

        protected override string PluginSystemName => "Misc.RigManagement";

        protected override string BeforeMenuSystemName => "Help";

        protected override Task<AdminMenuItem> GetAdminMenuItemAsync(IPlugin plugin)
        {
            var menuItem = new AdminMenuItem
            {
                Visible = true,
                SystemName = plugin.PluginDescriptor.SystemName,
                Title = plugin.PluginDescriptor.FriendlyName,
                IconClass = "fas fa-parachute-box",
                PermissionNames = new List<string> { StandardPermission.Security.ACCESS_ADMIN_PANEL }
            };

            menuItem.ChildNodes.Add(CreateMenuItem("ListRigs", "Rigs", "~/Admin/RigManagement/Rig/List"));
            menuItem.ChildNodes.Add(CreateMenuItem("ListRigComponents", "Components", "~/Admin/RigManagement/Component/List"));
            menuItem.ChildNodes.Add(CreateMenuItem("ListRentalCustomers", "Customers", "~/Admin/RigManagement/Customers/"));

            var reportingMenuItem = new AdminMenuItem
            {
                Visible = true,
                SystemName = "RigManagementReporting",
                Title = "Reporting",
                IconClass = "far fa-dot-circle"
            };

            reportingMenuItem.ChildNodes.Add(CreateMenuItem("PlannedMovesReport", "Planned Moves", "~/Admin/RigManagement/Reports/PlannedMoves"));
            reportingMenuItem.ChildNodes.Add(CreateMenuItem("ShortTermRentalReport", "Short Term Rental Report", "~/Admin/RigManagement/Reports/ShortTermHireData"));
            reportingMenuItem.ChildNodes.Add(CreateMenuItem("ServiceComponentsReport", "Service Components", "~/Admin/RigManagement/Reports/ServiceComponents"));
            menuItem.ChildNodes.Add(reportingMenuItem);

            return Task.FromResult(menuItem);
        }

        private static AdminMenuItem CreateMenuItem(string systemName, string title, string url)
        {
            return new AdminMenuItem
            {
                Visible = true,
                SystemName = systemName,
                Title = title,
                Url = url,
                IconClass = "far fa-dot-circle"
            };
        }
    }
}
