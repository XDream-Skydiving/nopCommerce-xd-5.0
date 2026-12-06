using DocumentFormat.OpenXml.Presentation;
using Nop.Core;
using System;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.Misc.RigManagement.Entities
{
    public class ViewRigsItem
    {
        /// <summary>
        /// Gets or sets the Rig Identifier.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the Rig Name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets whether the rig is deleted
        /// </summary>
        public bool Deleted { get; set; }
        /// <summary>
        /// Gets or sets the text notes.
        /// </summary>
        public string Notes { get; set; }
        /// <summary>
        /// Gets or sets the rig repack date.
        /// </summary>
        public DateTime? RepackDueDate { get; set; }
        /// <summary>
        /// Gets or sets whether the rig is listed for sale.
        /// </summary>
        public bool WebListed { get; set; }
        /// <summary>
        /// Gets or sets whether the rig is listed for rental.
        /// </summary>
        public bool RentListed { get; set; }

        
        public bool ShortRentListed { get; set; }
        /// <summary>
        /// Gets or sets whether the rig is listed for the current rental customer.
        /// </summary>
        public bool AvailableToRentalCustomerForPurchase { get; set; }     
        /// <summary>
        /// Gets or sets whether the rig listed online has purchase button enabled.
        /// </summary>
        public bool ShouldWebListedProductBeAvailable { get; set; }
        /// <summary>
        /// Gets or sets the associated web product.
        /// </summary>
        public int? WebListedProductId { get; set; }
        /// <summary>
        /// Gets or sets the associated web product.
        /// </summary>
        public decimal? WebListedPriceOverride { get; set; }

        public IPagedList<MinimalRigComponent> CurrentRigComponents { get; set; }

        public IPagedList<MinimalRigComponent> UpcomingRigComponents { get; set; }

        public int? HarnessMLW { get; set; }
        public string HarnessSize { get; set;}

        public int PackVolumeSizeIndex { get; set; }
        public string PackVolumeRange { get; set; }
        public string ContainerSize { get; set; }

        public string MainCanopyModel { get; set; }

        public string MainCanopySize { get; set; }

        public string ContainerSerialNumber { get; set; }

        public string PlannedMainCanopyModel { get; set; }

        public string PlannedMainCanopySize { get; set; }

        public int OwnerType { get; set; }

        public DateTime? SoldDate {  get; set; }

        public string CurrentRentalCustomerName { get; set; }

        public int? CurrentRentalCustomerId { get; set; }

        public DateTime? CurrentRentalEndDate { get; set; }

        public bool? CurrentRentalIsEnding { get; set; }

    }
}