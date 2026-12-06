using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;
using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Models.Reports
{
    public partial record RentalDepositsSearchModel : BaseSearchModel
    {
        #region Ctor

        public RentalDepositsSearchModel()
        {
            depositProductToSearch = null;
        }

        #endregion

        #region Properties

        public int? depositProductToSearch { get; set; }


        public IList<RentalDepositModel> Deposits { get; set; }

        #endregion

    }
}