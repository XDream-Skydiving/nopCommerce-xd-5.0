using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;
using DocumentFormat.OpenXml.Drawing.Charts;
using System;

namespace Nop.Plugin.Misc.RigManagement.Models.Reports
{
    /// <summary>
    /// Represents a low stock product model
    /// </summary>
    public partial record PlannedMovesModel : BaseNopEntityModel
    {
        #region Properties

        [NopResourceDisplayName("")]
        public string Reason { get; set; }

        [NopResourceDisplayName("")]
        public string InspectionNotes { get; set; }

        public string StaffMember { get; set; }

        [NopResourceDisplayName("")]
        public int RigComponentId { get; set; }

        [NopResourceDisplayName("")]
        public string RigComponentName { get; set; }

        [NopResourceDisplayName("")]
        public string RigComponentSN { get; set; }

        [NopResourceDisplayName("")]
        public string RigComponentColours { get; set; }
        [NopResourceDisplayName("")]
        public int RigComponentPlannedMoveCount { get; set; }

        //calculated (no longer from db)
        [NopResourceDisplayName("")]
        public int? RigFromId { get; set; }

        [NopResourceDisplayName("")]
        public string RigFromName { get; set; }

        [NopResourceDisplayName("")]
        public string LastTextLocation { get; set; }

        [NopResourceDisplayName("")]
        public int? RigToId { get; set; }

        [NopResourceDisplayName("")]
        public string RigToName { get; set; }

        [NopResourceDisplayName("")]
        public string LocationText { get; set; }

        [NopResourceDisplayName("")]
        public DateTime? MoveDate { get; set; }

        [NopResourceDisplayName("")]
        public int CurrentJumpCount { get; set; }

        [NopResourceDisplayName("")]
        public DateTime? NextMaintenanceRigComponentDate { get; set; }

        [NopResourceDisplayName("")]
        public string NextMaintenanceRigComponentText { get; set; }


        #endregion
    }
}