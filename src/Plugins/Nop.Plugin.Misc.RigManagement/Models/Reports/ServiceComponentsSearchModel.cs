using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Misc.RigManagement.Models.Reports
{
    /// <summary>
    /// Represents a low stock product search model
    /// </summary>
    public partial record ServiceComponentsSearchModel : BaseSearchModel
    {
        #region Ctor

        public ServiceComponentsSearchModel()
        {
            
            ComponentTypeId = null;
        }

        #endregion

        #region Properties

        public int? ComponentTypeId { get; set; }
        

        #endregion
    }
}