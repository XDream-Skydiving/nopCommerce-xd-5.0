using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Misc.RigManagement.Models.Reports
{
    /// <summary>
    /// Represents a low stock product search model
    /// </summary>
    public partial record PlannedMovesSearchModel : BaseSearchModel
    {
        #region Ctor

        public PlannedMovesSearchModel()
        {
            PlannedDateOptions = new List<SelectListItem>();
            SearchPublishedId = 1; //XD Update: Default to searching published only
        }

        #endregion

        #region Properties

        [NopResourceDisplayName("Admin.Reports.LowStock.SearchPublished")]
        public int SearchPublishedId { get; set; }
        public IList<SelectListItem> PlannedDateOptions { get; set; }

        #endregion
    }
}