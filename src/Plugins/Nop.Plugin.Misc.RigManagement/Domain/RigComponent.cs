using Nop.Core;
using System;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.Misc.RigManagement.Domain
{
    public partial class RigComponent : BaseEntity
    {
        ///// <summary>
        ///// Gets or sets the Rig Component Identifier.
        ///// </summary>
        //public int Id { get; set; }
        /// <summary>
        /// Gets or sets the Rig Component Type.
        /// </summary>
        public int ComponentTypeId { get; set; }
        /// <summary>
        /// Gets or sets the Model Name.
        /// </summary>
        public string ModelName { get; set; }
        /// <summary>
        /// Gets or sets the Admin Comment.
        /// </summary>
        public string AdminComment { get; set; }
        /// <summary>
        /// Gets or sets the Model / Size / Type.
        /// </summary>
        public string ModelSizeType { get; set; }

        public string LineType { get; set; }
        /// <summary>
        /// Gets or sets the Component Serial Number.
        /// </summary>
        public string SerialNumber { get; set; }
        /// <summary>
        /// Gets or sets the Component Date of Manufactor.
        /// </summary>
        public DateTime? DOM { get; set; }
        /// <summary>
        /// Gets or sets the Customers Insurance Value.
        /// </summary>
        public decimal CustomerInsuranceValue { get; set; }
        /// <summary>
        /// Gets or sets the Components Colours.
        /// </summary>
        public string Colours { get; set; }
        /// <summary>
        /// Gets or sets the Components Accessories.
        /// </summary>
        public string Accessories { get; set; }
        /// <summary>
        /// Gets or sets the Stock Value.
        /// </summary>
        public decimal StockValue { get; set; }
        /// <summary>
        /// Gets or sets the Stock Value Minus VAT.
        /// </summary>
        public decimal VATFreeValue { get; set; }
        /// <summary>
        /// Gets or sets the List Price.
        /// </summary>
        public decimal ListPrice { get; set; }
        /// <summary>
        /// Gets or sets the minimum sale price.
        /// </summary>
        public decimal MinSalePrice { get; set; }
        /// <summary>
        /// Gets or sets the calculated price.
        /// </summary>
        public decimal? CalculatedPrice { get; set; }
        /// <summary>
        /// Gets or sets the calculated price date.
        /// </summary>
        public DateTime? CalculatedPriceDate { get; set; }
        /// <summary>
        /// Gets or sets the web sale list.
        /// </summary>
        public bool WebSaleList { get; set; }
        /// <summary>
        /// Gets or sets the Listed Product Id.
        /// </summary>
        public int? WebListedProductId { get; set; }
        
        /// <summary>
        /// Gets or sets web rent list.
        /// </summary>
        public bool WebRentList { get; set; }
        
        /// <summary>
        /// Gets or sets the date for next maintenance.
        /// </summary>
        public DateTime? NextMaintenanceDate { get; set; }
        /// <summary>
        /// Gets or sets the notes for next maintenance.
        /// </summary>
        public string NextMaintenanceNotes { get; set; }
        /// <summary>
        /// Gets or sets the Harness MLW.
        /// </summary>
        public int? HarnessMLW { get; set; }
        /// <summary>
        /// Gets or sets the Harness size.
        /// </summary>
        public string HarnessSize { get; set; }
        /// <summary>
        /// Gets or sets the Purchase date.
        /// </summary>
        public DateTime? PurchaseDate { get; set; }
        /// <summary>
        /// Gets or sets the Purchase date.
        /// </summary>
        public DateTime? RequiredDate { get; set; }
        /// <summary>
        /// Gets or sets the Purchaser Information.
        /// </summary>
        public string PurchasedFrom { get; set; }
        /// <summary>
        /// Gets or sets the Purchased Price.
        /// </summary>
        public decimal? PurchasePrice { get; set; }
        /// <summary>
        /// Gets or sets the SupplierOrderNo.
        /// </summary>
        public string SupplierOrderNo { get; set; }
        /// <summary>
        /// Gets or sets the Xero Billing Link.
        /// </summary>
        public string XeroBillLink { get; set; }
        /// <summary>
        /// Gets or sets the expected arrival date.
        /// </summary>
        public DateTime? ExpectedDate { get; set; }
        /// <summary>
        /// Gets or sets the actual arrival date.
        /// </summary>
        public DateTime? RecievedDate { get; set; }
        /// <summary>
        /// Gets or sets the sold date.
        /// </summary>
        public DateTime? SoldDate { get; set; }
        /// <summary>
        /// Gets or sets the sold price.
        /// </summary>
        public decimal? SoldPrice { get; set; }
        /// <summary>
        /// Gets or sets the sold link.
        /// </summary>
        public string SoldLink { get; set; }

        public string SoldTo { get; set; }
        /// <summary>
        /// Gets or sets the owner type.
        /// </summary>
        public int OwnerType { get; set; }
        /// <summary>
        /// Gets or sets whether is soft deleted.
        /// </summary>
        public bool Deleted { get; set; }
        /// <summary>
        /// Gets or sets Main Canopy Pack Volume Mapping.
        /// </summary>
        public int? MainCanopyPackVolumeId { get; set; }

        /// <summary>
        /// Gets or sets the Supplier Order Status.
        /// </summary>
        public int SupplierOrderStatus { get; set; }
    }
}