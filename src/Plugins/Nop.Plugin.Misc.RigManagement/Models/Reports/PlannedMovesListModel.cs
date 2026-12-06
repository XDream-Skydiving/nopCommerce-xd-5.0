using Nop.Web.Framework.Models;

namespace Nop.Plugin.Misc.RigManagement.Models.Reports
{
    /// <summary>
    /// Represents a low stock product list model
    /// </summary>
    public partial record PlannedMovesListModel : BasePagedListModel<PlannedMovesModel>
    {
    }
}