using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.Misc.RigManagement.Models;
using Nop.Plugin.Misc.RigManagement.Services;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Directory;
using Nop.Services.Security;
using Nop.Services.Shipping;
using Nop.Web.Areas.Admin.Models.Catalog;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Misc.RigManagement.Components
{

    /// <summary>
    /// Represents view component to render an additional block on the product details page in the admin area
    /// </summary>
    [ViewComponent(Name = "HomePageWidget")]
    public class HomepageWidgetViewComponent : NopViewComponent
    {
        #region Fields

        private readonly ICountryService _countryService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IPermissionService _permissionService;
        private readonly IProductService _productService;
        private readonly IShippingPluginManager _shippingPluginManager;
        private readonly IRigManagementService _rigManagementService;

        #endregion

        #region Ctor

        public HomepageWidgetViewComponent(ICountryService countryService,
            IGenericAttributeService genericAttributeService,
            IPermissionService permissionService,
            IProductService productService,
            IShippingPluginManager shippingPluginManager,
            IRigManagementService rigManagementService)
        {
            _countryService = countryService;
            _genericAttributeService = genericAttributeService;
            _permissionService = permissionService;
            _productService = productService;
            _shippingPluginManager = shippingPluginManager;
            _rigManagementService = rigManagementService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invoke the widget view component
        /// </summary>
        /// <param name="widgetZone">Widget zone</param>
        /// <param name="additionalData">Additional parameters</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the view component result
        /// </returns>
        public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
        {

            if (!widgetZone.Equals(AdminWidgetZones.DashboardOrderreportsAfter))
                return Content(string.Empty);

            var getOverview = await _rigManagementService.GetRigManagementOverviewAsync();
            var viewModel = new RigManagementIndexModel
            {
                //TotalCompleteRigs = getOverview.TotalCompleteRigs,
                TotalRigComponents = getOverview.TotalRigComponents,
                TotalRigs = getOverview.TotalRigs,
                Rigs = getOverview.Rigs,
                TotalCustomers  = getOverview.TotalCustomers
            };


            return View("~/Plugins/Misc.RigManagement/Views/Components/HomePageWidget.cshtml", viewModel);
        }

        #endregion
    }
}