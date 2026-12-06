using Nop.Core;
using Nop.Plugin.Misc.RigManagement.Enums;
using System;

namespace Nop.Plugin.Misc.RigManagement.Domain
{
    public partial class Rig : BaseEntity
    {
        ///// <summary>
        ///// Gets or sets the Rig Identifier.
        ///// </summary>
        //public int Id { get; set; }
        /// <summary>
        /// Gets or sets the Rig Name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the Rig Reserve Repack Date.
        /// </summary>
        public DateTime? RepackDueDate { get; set; }
        /// <summary>
        /// Gets or sets whether Rig is Available for Rental.
        /// </summary>
        public bool RentListed { get; set; }
        /// <summary>
        /// Gets or sets whether Rig is Available for Sale.
        /// </summary>
        public bool WebSaleList { get; set; }
        /// <summary>
        /// Gets or sets the Rig Store Product Id.
        /// </summary>
        public int? WebListedProductId { get; set; }
        
        /// <summary>
        /// Gets or sets Store Product Price Override.
        /// </summary>
        public decimal? WebListedPriceOverride { get; set; }
        /// <summary>
        /// Gets or sets whether Rig is Available to Purchase for Rental Customer.
        /// </summary>
        public bool AvailableToRentalCustomerForPurchase { get; set; }
        /// <summary>
        /// Gets or sets Rig Notes.
        /// </summary>
        public string Notes { get; set; }
        /// <summary>
        /// Gets or sets Rig Soft Deletion.
        /// </summary>
        public bool Deleted { get; set; }
        /// <summary>
        /// Gets or sets whether Rig is Available for Per Jump Rental.
        /// </summary>
        public bool ShortRentListed { get; set; }
        /// <summary>
        /// Gets or sets the current Rig Rental State.
        /// </summary>
        public int? RentalState { get; set; }

        public DateTime? SoldDate { get; set; }

        public int OwnerType { get; set; }
    }
}