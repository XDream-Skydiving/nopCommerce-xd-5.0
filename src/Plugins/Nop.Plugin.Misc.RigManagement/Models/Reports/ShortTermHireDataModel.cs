using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Models.Reports
{
    /// <summary>
    /// Represents a 
    /// </summary>
    public partial record ShortTermHireWeekModel : BaseNopEntityModel
    {

        [NopResourceDisplayName("")]
        public int Year { get; set; }

        [NopResourceDisplayName("")]
        public int WeekNoOrMonthNo { get; set; }

        [NopResourceDisplayName("")]
        public DateTime WCDate { get; set; }

        [NopResourceDisplayName("")]
        public List<KeyValuePair<String, int>> RigJumps { get; set; }

    }

    public partial record ShortTermHireSearchModel : BaseSearchModel
    {
        #region Ctor

        public ShortTermHireSearchModel()
        {
            StartDate = DateTime.Now.AddDays(-7*26); //Last 6 months
            EndDate = DateTime.Now;
        }

        #endregion

        #region Properties

        [NopResourceDisplayName("")]

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public List<ShortTermHireWeekModel> rentalData { get; set; }

        public List<String> RigList { get; set; }

        public ShortTermHireReportType ReportType { get; set; }

        #endregion
    }

    public enum ShortTermHireReportType
    {
        ByWeek = 0, 
        ByMonth = 1,
        ByHarness = 3
    }


}