using Nop.Core;
using Nop.Plugin.Misc.RigManagement.Enums;
using System;

namespace Nop.Plugin.Misc.RigManagement.Domain
{
    public partial class RentalPeriod : BaseEntity
    {
        /// <summary>
        /// Gets or sets the Customer Identifier.
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the Start Date of the rental period.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the End Date of the rental period.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets whether the rental period auto-renews.
        /// </summary>
        //public RenewalType? NextRenewalType { get; set; }
        public int RenewalType { get; set; }

        /// <summary>
        /// Gets or sets the rental fee.
        /// </summary>
        public decimal RentalFee { get; set; }

        /// <summary>
        /// Gets or sets the liability fee.
        /// </summary>
        public decimal LiabilityFee { get; set; }

        /// <summary>
        /// Gets or sets the Xero Invoice Identifier.
        /// </summary>
        public Guid? XeroInvoiceId { get; set; }

        public string XeroInvoiceName { get; set; }

        /// <summary>
        /// Gets or sets the Xero Repeating Invoice Identifier.
        /// </summary>
        public Guid? XeroRepeatingInvoiceId { get; set; }

        /// <summary>
        /// Gets or sets the GoCardless Payment Identifier.
        /// </summary>
        public string GCPayment { get; set; }

        /// <summary>
        /// Gets or sets the GoCardless Mandate Identifier.
        /// </summary>
        public string GCMandate { get; set; }
    }
}
