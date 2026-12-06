using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Services.Security;
using Nop.Plugin.Misc.RigManagement.Factories;
using Nop.Plugin.Misc.RigManagement.Models.Reports;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Framework;

namespace Nop.Plugin.Misc.RigManagement.Controllers
{
    [AutoValidateAntiforgeryToken]
    [AuthorizeAdmin]
    public partial class RigManagementReportController : Nop.Web.Areas.Admin.Controllers.BaseAdminController
    {
        #region Fields

        private readonly IRigManagementReportModelFactory _reportModelFactory;
        private static readonly string viewDirectory = "~/Plugins/Misc.RigManagement/Views/";

        #endregion

        #region Ctor

        public RigManagementReportController(IRigManagementReportModelFactory reportModelFactory)
        {
            _reportModelFactory = reportModelFactory;
        }

        #endregion

        #region Methods

        #region Planned Moves

        [Route("Admin/RigManagement/Reports/PlannedMoves")]
        [CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW)]
        public virtual async Task<IActionResult> PlannedMoves()
        {
            //prepare model
            var model = await _reportModelFactory.PreparePlannedMovesSearchModelAsync(new PlannedMovesSearchModel());

            return View($"{viewDirectory}Reports/PlannedMoves.cshtml", model);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Reports/PlannedMoves")]
        [CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW, CheckPermissionAttribute.CheckPermissionResultType.Json)]
        public virtual async Task<IActionResult> PlannedMovesList(PlannedMovesSearchModel searchModel)
        {
            //prepare model
            var model = await _reportModelFactory.PreparePlannedMovesListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #region Short Term Hire Report

        [Route("Admin/RigManagement/Reports/ShortTermHireData")]
        [CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW)]
        public virtual async Task<IActionResult> ShortTermHireData()
        {
            //prepare model
            var model = await _reportModelFactory.PrepareShortTermHireModelAsync(new ShortTermHireSearchModel());

            return View($"{viewDirectory}Reports/ShortTermHireData.cshtml", model);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Reports/ShortTermHireData")]
        [CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW)]
        public virtual async Task<IActionResult> ShortTermHireData(ShortTermHireSearchModel searchModel)
        {
            //prepare model
            var model = await _reportModelFactory.PrepareShortTermHireModelAsync(searchModel);

            return View($"{viewDirectory}Reports/ShortTermHireData.cshtml", model);
        }

        #endregion

        #region Service Components

        [Route("Admin/RigManagement/Reports/ServiceComponents")]
        [CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW)]
        public virtual async Task<IActionResult> ServiceComponents()
        {
            //prepare model
            var model = await _reportModelFactory.PrepareServiceComponentsSearchModelAsync(new ServiceComponentsSearchModel());

            return View($"{viewDirectory}Reports/ServiceComponents.cshtml", model);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Reports/ServiceComponents")]
        [CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW, CheckPermissionAttribute.CheckPermissionResultType.Json)]
        public virtual async Task<IActionResult> ServiceComponents(ServiceComponentsSearchModel searchModel)
        {
            //prepare model
            var model = await _reportModelFactory.PrepareServiceComponentsListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #region Rental Deposits

        //[Route("Admin/RigManagement/Reports/RentalDeposits")]
        //[CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW)]
        //public virtual async Task<IActionResult> RentalDeposits()
        //{
        //    //prepare model
        //    var model = await _reportModelFactory.PrepareRentalDepositSearchModelAsync(new RentalDepositsSearchModel());

        //    return View($"{viewDirectory}Reports/RentalDeposits.cshtml", model);
        //}

        //[HttpPost]
        //[Route("Admin/RigManagement/Reports/RentalDeposits")]
        //[CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW)]
        //public virtual async Task<IActionResult> RentalDepositsList(RentalDepositsSearchModel searchModel)
        //{
        //    //prepare model
        //    var model = await _reportModelFactory.PrepareRentalDepositSearchModelAsync(searchModel);

        //    return View($"{viewDirectory}Reports/RentalDeposits.cshtml", model);
        //}

        #endregion

        #region Rental Waiting List

        //[Route("Admin/RigManagement/Reports/RentalWaitingList")]
        //[CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW)]
        //public virtual async Task<IActionResult> RentalWaitingList()
        //{
        //    //prepare model
        //    var model = await _reportModelFactory.PrepareRentalWaitingListModelAsync(new RentalWaitingListModel());

        //    return View($"{viewDirectory}Reports/RentalWaitingList.cshtml", model);
        //}

        //[HttpPost]
        //[Route("Admin/RigManagement/Reports/RentalWaitingList")]
        //[CheckPermission(StandardPermission.Catalog.PRODUCTS_VIEW)]
        //public virtual async Task<IActionResult> RentalWaitingList(RentalWaitingListModel searchModel)
        //{
        //    //prepare model
        //    var model = await _reportModelFactory.PrepareRentalWaitingListModelAsync(searchModel);

        //    return View($"{viewDirectory}Reports/RentalWaitingList.cshtml", model);
        //}

        #endregion

        #endregion
    }
}
