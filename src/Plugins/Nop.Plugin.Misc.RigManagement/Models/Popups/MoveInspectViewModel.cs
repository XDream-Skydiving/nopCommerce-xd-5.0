using Nop.Core.Domain.Customers;
using Nop.Web.Areas.Admin.Models.Customers;
using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.Misc.RigManagement.Models.Popups
{
    public partial record MoveInspectViewModel : BaseNopEntityModel
    {
        public string RigFromName { get; set; }

        public string FromText { get; set; }
        public string RigToName { get; set; }
        public int? RigFromId { get; set; }
        public int? RigToId { get; set; }
        public int RigComponentId { get; set; }
        public int ComponentTypeId { get; set; }
        public string RigComponentName { get; set; }
        public string RigComponentColours { get; set; }
        public string Notification { get; set; }
        public string NotificationLevel { get; set; }
        public bool ShowAADJumpCounter { get; set; }
        [UIHint("DateNullable")]
        public DateTime? MoveDate { get; set; }

        /// <summary>
        /// Gets or sets the earliest allowed move date.
        /// </summary>
        public DateTime? MoveDateMin { get; set; }

        public bool IsServiceable { get; set; }
        public bool IsComplete { get; set; }
        public int? LatestRigFromAADJumpCount { get; set; }
        public List<CustomerModel> AdminUsers { get; set; }

        public int? RigFromAADJumpCount { get; set; }
        public int? RigToAADJumpCount { get; set; }

        /// <summary>
        /// Gets or sets the Rig Component Move Type.
        /// </summary>
        public string MoveType { get; set; }
        /// <summary>
        /// Gets or sets location
        /// </summary>
        public string LocationText { get; set; }
        /// <summary>
        /// Gets or sets Actioning Staff Member.
        /// </summary>
        public int? StaffMember { get; set; }
        /// <summary>
        /// Gets or sets Inspection Notes.
        /// </summary>
        public string InspectionNotes { get; set; }

        public bool IsReline { get; set; }

        public string LastInspectionNotes { get; set; }
        /// <summary>
        /// Gets or sets Component Move Reason.
        /// </summary>
        public string Reason { get; set; }

        public int? JumpIncrement { get; set; }

        public bool ShowLineTrim { get; set; }

        public decimal? LineTrim {  get; set; }

        public decimal? LastLineTrim { get; set; }

        public string Accessories { get; set; }
    }
}