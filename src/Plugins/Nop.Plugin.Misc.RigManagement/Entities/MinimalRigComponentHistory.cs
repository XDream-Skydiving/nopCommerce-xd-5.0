using Nop.Plugin.Misc.RigManagement.Domain;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Entities
{
    public class MinimalRigComponentHistory
    {
        public int? ComponentMoveId { get; set; }
        public int ComponentId { get; set; }
        
        public int ComponentTypeId { get; set; }
        public string ComponentTypeName { get; set; }
        public string ModelName { get; set; }
        public string ModelSizeType { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? DateIn {  get; set; }
        public DateTime? DOM { get; set; }
        //public string HarnessSize { get; set; }
        //public int? HarnessMLW { get; set; }
        public string Colours { get; set; }

        public int? FromRigId { get; set; }

        public string FromRigName { get; set; }

        public DateTime? DateOut { get; set; }
        public int? ToRigId { get; set; }

        public string ToRigName { get; set; }

        //public string Accessories { get; set; }

        //public DateTime? NextMaintenanceDate { get; set; } 
        //public string NextMaintenanceNotes { get; set; }
        //public bool Serviceable { get; set; }
        //public bool? IsCompatible { get; set; }
        //public int JumpTotal { get; set; }
        //public List<RigComponentRigMove> UpcomingEvents { get; set; }        
        ////public List<Tuple<string, DateTime?>> PlannedMoves { get; set; }
        //public int MoveCount { get; set; }
        //public DateTime? LastMoveDate { get; set; }
        //public int? CurrentRigId { get; set; }
        //public string RigLocation { get; set; }

        //public string RigLocationSize { get; set; }
        //public int? RigToId { get; set; }
        //public string Location { get; set; }

        //public DateTime? RecievedDate { get; set; }
        //public DateTime? ExpectedDate { get; set; }
        //public DateTime? SoldDate { get; set; }
        //public int SupplerOrderStatus { get; set; }


        //public decimal StockValue { get; set; }
        //public decimal ListPrice { get; set; }


        //public int OwnerType { get; set; }
        //public bool WebSaleList { get; set; }
        //public bool WebRentList { get; set; }

        //public bool Deleted { get; set; }

    }
}