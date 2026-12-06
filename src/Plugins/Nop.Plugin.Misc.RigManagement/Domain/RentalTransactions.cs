using Nop.Core;
using System;

namespace Nop.Plugin.Misc.RigManagement.Domain
{
    public class RentalTransactions : BaseEntity
    {
        /// <summary>
        /// Gets or sets the email address associated with the rental transaction.
        /// </summary>
        //public string EmailAddress { get; set; }

        public int CustomerId { get; set; }
        /// <summary>
        /// Gets or sets the Stripe transaction Id.
        /// </summary>
        public string TxId { get; set; }
        /// <summary>
        /// Gets or sets the Rig Id associated with the rental transaction.
        /// </summary>
        public int? RigId { get; set; }

        public string RigName { get; set; }

        /// <summary>
        /// Gets or sets the transaction state.
        /// </summary>
        public int TransactionState { get; set; }
        /// <summary>
        /// Gets or sets the transaction start date and time.
        /// </summary>
        public DateTime TransactionStartDate { get; set; }
        /// <summary>
        /// Gets or sets the transaction end date and time.
        /// </summary>
        public DateTime? TransactionEndDate { get; set; }
        /// <summary>
        /// Gets or sets the transaction type.
        /// </summary>
        public int TransactionType { get; set; }
        /// <summary>
        /// Gets or sets the monetary amount exchanged on this transaction.
        /// </summary>
        public decimal? Amount { get; set; }
        /// <summary>
        /// Gets or sets the administration fee for this transaction for Stripe accounting.
        /// </summary>
        public decimal? AdministrationFee { get; set; }
        /// <summary>
        /// Gets or sets the Rig Rental Ticket Balance Change this Transaction executed.
        /// </summary>
        public decimal TicketChange { get; set; }

        public int TicketBalance { get; set; }

        public decimal PackjobBalance { get; set; }
    }
}
