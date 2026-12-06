//using System;
//using System.Collections.Generic;

//namespace Nop.Plugin.Misc.RigManagement.Entities
//{
//    public class ViewRigComponentsItem
//    {
//        /// <summary>
//        /// Gets or sets the Rig Component Identifier.
//        /// </summary>
//        public int Id { get; set; }
//        /// <summary>
//        /// Gets or sets the Rig Component Type.
//        /// </summary>
//        public int ComponentTypeId { get; set; }
//        /// <summary>
//        /// Gets or sets the Model Name.
//        /// </summary>
//        public string ModelName { get; set; }
//        /// <summary>
//        /// Gets or sets the text location.
//        /// </summary>
//        public string Location { get; set; } //This is calculated from the latest move record
//        /// <summary>
//        /// Gets or sets the rig location.
//        /// </summary>
//        public string RigLocation { get; set; }
//        /// <summary>
//        /// Gets or sets the Model / Size / Type.
//        /// </summary>
//        public string ModelSizeType { get; set; }
//        /// <summary>
//        /// Gets or sets the Component Serial Number.
//        /// </summary>
//        public string SerialNumber { get; set; }
//        /// <summary>
//        /// Gets or sets the Component Date of Manufactor.
//        /// </summary>
//        public DateTime? DOM { get; set; }
//        /// <summary>
//        /// Gets or sets the Component Colours.
//        /// </summary>
//        public string Colours { get; set; }
//        /// <summary>
//        /// Gets or sets the Stock Value.
//        /// </summary>
//        public decimal StockValue { get; set; }
//        /// <summary>
//        /// Gets or sets the List Price.
//        /// </summary>
//        public decimal ListPrice { get; set; }
//        /// <summary>
//        /// Gets or sets the List Price.
//        /// </summary>
//        public string ListPriceFormatted { get; set; }
//        /// <summary>
//        /// Gets or sets the web sale list.
//        /// </summary>
//        public bool WebSaleList { get; set; }
//        /// <summary>
//        /// Gets or sets web rent list.
//        /// </summary>
//        public bool WebRentList { get; set; }
//        /// <summary>
//        /// Gets or sets the date for next maintenance.
//        /// </summary>
//        public DateTime? NextMaintenanceDate { get; set; }
//        /// <summary>
//        /// Gets or sets the MLW size.
//        /// </summary>
//        public int? HarnessMLW { get; set; }
//        /// <summary>
//        /// Gets or sets the Harness size.
//        /// </summary>
//        public string HarnessSize { get; set; }
//        /// <summary>
//        /// Gets or sets the expected arrival date.
//        /// </summary>
//        public DateTime? ExpectedDate { get; set; }
//        /// <summary>
//        /// Gets or sets the actual arrival date.
//        /// </summary>
//        public DateTime? RecievedDate { get; set; }

//        /// <summary>
//        /// Gets or sets the actual arrival date.
//        /// </summary>
//        public DateTime? SoldDate { get; set; }
//        /// <summary>
//        /// Gets or sets the owner type.
//        /// </summary>
//        public int OwnerType { get; set; }
//        /// <summary>
//        /// Gets or sets the latest servicability move record.
//        /// </summary>
//        public bool? Servicable { get; set; }

//        /// <summary>
//        /// Gets or sets the move count
//        /// </summary>
//        public int MoveCount { get; set; }

//        /// <summary>
//        /// Gets or sets the last inspection date
//        /// </summary>
//        public DateTime? LastMoveDate { get; set; }

//        /// <summary>
//        /// Gets or sets the supplier order status
//        /// </summary>
//        public int SupplerOrderStatus { get; set; }

//        public List<Tuple<string, DateTime?>> PlannedMoves { get; set; }

//    }
//}