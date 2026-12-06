using Nop.Plugin.Misc.RigManagement.Domain;
using System;

namespace Nop.Plugin.Misc.RigManagement.Entities
{
    public class RigComponentRigMoveItem
    {
        /// <summary>
        /// Gets or sets the Rig Component Rig Move Identifier.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the Rig Component Identifier.
        /// </summary>
        public int RigComponentId { get; set; }
        /// <summary>
        /// Gets or sets the Rig From Friendly Name.
        /// </summary>
        public string RigFromFriendlyName { get; set; }
        /// <summary>
        /// Gets or sets the Rig From AAD Jump Count.
        /// </summary>
        public int? RigFromAADJumpCount { get; set; }
        /// <summary>
        /// Gets or sets the Rig To Identifier.
        /// </summary>
        public int? RigToId { get; set; }
        /// <summary>
        /// Gets or sets the Rig To Friendly Name.
        /// </summary>
        public string RigToFriendlyName { get; set; }
        /// <summary>
        /// Gets or sets the Rig To AAD Jump Count.
        /// </summary>
        public int? RigToAADJumpCount { get; set; }
        /// <summary>
        /// Gets or sets the Component Move Date.
        /// </summary>
        public DateTime? MoveDate { get; set; }
        /// <summary>
        /// Gets or sets Is Move Complete.
        /// </summary>
        public bool IsComplete { get; set; }
        /// <summary>
        /// Gets or sets Actioning Staff Member.
        /// </summary>
        public int? StaffMember { get; set; }
        /// <summary>
        /// Gets or sets Actioning Staff Member.
        /// </summary>
        public string StaffMemberName { get; set; }
        /// <summary>
        /// Gets or sets Component Move Reason.
        /// </summary>
        public string Reason { get; set; }
        /// <summary>
        /// Gets or sets Component Servicability.
        /// </summary>
        public bool IsServiceable { get; set; }
        /// <summary>
        /// Gets or sets Inspection Notes.
        /// </summary>
        public string InspectionNotes { get; set; }

        /// <summary>
        /// Gets or sets whether relined.
        /// </summary>
        public bool IsReline { get; set; }

        public decimal? LineTrim { get; set; }
        /// <summary>
        /// Gets or sets the Jump Count since last Move.
        /// </summary>
        public int? JumpsSinceLastMove { get; set; }
        /// <summary>
        /// Gets or sets the Total Jump Count.
        /// </summary>
        public int JumpTotal { get; set; }

        public int JumpsSinceReline { get; set; }
        /// <summary>
        /// Gets or sets if is Current Component.
        /// </summary>
        public bool IsCurrent { get; set; }
        /// <summary>
        /// Gets or sets location
        /// </summary>
        public string LocationText { get; set; }
        /// <summary>
        /// Gets or sets whether move has been cancelled.
        /// </summary>
        public bool IsCancelled { get; set; }
        /// <summary>
        /// Gets or sets the previous move record reference Id.
        /// </summary>
        public int? PreviousRigComponentRigMoveId { get; set; }
        /// <summary>
        /// Gets or sets (in memory) the previous move record.
        /// </summary>
        public virtual RigComponentRigMove PreviousRigComponentRigMove { get; set; }
    
        public string Accessories { get; set; }
    }
}