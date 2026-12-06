using Nop.Plugin.Misc.RigManagement.Domain;
using Nop.Plugin.Misc.RigManagement.Entities;
using Nop.Plugin.Misc.RigManagement.Models.Popups;
using Nop.Web.Framework.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.Misc.RigManagement.Models
{
    public class ViewRigComponentModel
    {
        public int Id { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.ownerType")]
        public int OwnerType { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.componentTypeId")]
        public int ComponentTypeId { get; set; }

        [NopResourceDisplayName("plugins.rigmanagement.modelName")]
        public string ModelName { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.modelSizeType")]
        public string ModelSizeType { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.serialNumber")]
        public string SerialNumber { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.dom")]
        [UIHint("DateMY")]
        public DateTime? DOM { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.customerInsuranceValue")]
        public decimal CustomerInsuranceValue { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.colours")]
        public string Colours { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.adminComment")]
        public string AdminComment { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.accessories")]
        public string Accessories { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.stockValue")]
        public decimal StockValue { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.vatFreeValue")]
        public decimal VATFreeValue { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.listPrice")]
        public decimal ListPrice { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.minSalePrice")]
        public decimal MinSalePrice { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.webSaleList")]
        public bool WebSaleList { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.webListedProductId")]
        public int? WebListedProductId { get; set; }

        [NopResourceDisplayName("plugins.rigmanagement.webRentList")]
        public bool WebRentList { get; set; }

        [NopResourceDisplayName("plugins.rigmanagement.nextMaintenanceDate")]
        [UIHint("DateMY")]
        public DateTime? NextMaintenanceDate { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.nextMaintenanceNotes")]
        public string NextMaintenanceNotes { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.harnessMLW")]
        [UIHint("Int32Nullable")]
        public int? HarnessMLW { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.harnessSize")]
        public string HarnessSize { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.purchaseDate")]
        [UIHint("DateNullable")]
        public DateTime? PurchaseDate { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.requiredDate")]
        [UIHint("DateNullable")]
        public DateTime? RequiredDate { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.purchasedFrom")]
        public string PurchasedFrom { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.purchasePrice")]
        public decimal? PurchasePrice { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.supplierOrderNo")]
        public string SupplierOrderNo { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.xeroBillLink")]
        public string XeroBillLink { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.expectedDate")]
        [UIHint("DateNullable")]
        public DateTime? ExpectedDate { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.recievedDate")]
        [UIHint("DateNullable")]
        public DateTime? RecievedDate { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.soldDate")]
        [UIHint("DateNullable")]
        public DateTime? SoldDate { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.soldPrice")]
        public decimal? SoldPrice { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.soldLink")]
        public string SoldLink { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.soldTo")]
        public string SoldTo { get; set; }
        [NopResourceDisplayName("plugins.rigmanagement.lineType")]
        public string LineType { get; set; }
        public int? MainCanopyPackVolumeId { get; set; }

        public IEnumerable<int> SelectedContainerPackVolumeIds { get; set; }
        public bool Serviceable { get; set; }

        public bool Deleted { get; set; }

        [NopResourceDisplayName("plugins.rigmanagement.supplierOrderStatus")]
        public int SupplierOrderStatus { get; set; }
        public List<RigComponentRigMoveItem> RigComponentMoveRecords { get; set; }

        [NopResourceDisplayName("plugins.rigmanagement.availablePackVolumes")]
        public IEnumerable<PackVolumeSize> AvailablePackVolumes { get; set; }

        public List<RentalItemViewModel> RentalCustomers { get; set; }
    }
}