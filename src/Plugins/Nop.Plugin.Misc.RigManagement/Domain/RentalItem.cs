using Nop.Core;
using Nop.Plugin.Misc.RigManagement.Enums;
using System;

namespace Nop.Plugin.Misc.RigManagement.Domain
{
    public partial class RentalItem : BaseEntity
    {
        /// <summary>
        /// Gets or sets the Customer Identifier.
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the Rig Identifier.
        /// </summary>
        public int? RigId { get; set; }

        /// <summary>
        /// Gets or sets the Component Identifier.
        /// </summary>
        public int? ComponentId { get; set; }

        /// <summary>
        /// Gets or sets the Start Date of the rental item.
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the End Date of the rental item.
        /// </summary>
        public DateTime? EndDate { get; set; }
    }
}
