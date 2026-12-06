using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Plugin.Misc.RigManagement.Models.Reports;
using Nop.Web.Areas.Admin.Models.Reports;

namespace Nop.Plugin.Misc.RigManagement.Factories
{
    /// <summary>
    /// Represents the report model factory
    /// </summary>
    public partial interface IRigManagementReportModelFactory
    {

        #region PlannedMovesProduct

        /// <summary>
        /// Prepare planned moves product search model
        /// </summary>
        /// <param name="searchModel">planned moves product search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the planned moves product search model
        /// </returns>
        Task<PlannedMovesSearchModel> PreparePlannedMovesSearchModelAsync(PlannedMovesSearchModel searchModel);

        /// <summary>
        /// Prepare paged planned moves product list model
        /// </summary>
        /// <param name="searchModel">planned moves product search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the planned moves product list model
        /// </returns>
        Task<PlannedMovesListModel> PreparePlannedMovesListModelAsync(PlannedMovesSearchModel searchModel);

        Task<ShortTermHireSearchModel> PrepareShortTermHireModelAsync(ShortTermHireSearchModel searchModel);

        #endregion


        Task<ServiceComponentsSearchModel> PrepareServiceComponentsSearchModelAsync(ServiceComponentsSearchModel searchModel);
        Task<List<ServiceComponentModel>> PrepareServiceComponentsListModelAsync(ServiceComponentsSearchModel searchModel);
    //    Task<RentalDepositsSearchModel> PrepareRentalDepositSearchModelAsync(RentalDepositsSearchModel searchModel);

    //    Task<RentalWaitingListModel> PrepareRentalWaitingListModelAsync(RentalWaitingListModel searchModel);
    }
}
