using Nop.Core;
using Nop.Plugin.Misc.RigManagement.Entities;
using Nop.Plugin.Misc.RigManagement.Domain;
using System.Collections.Generic;
using System;

namespace Nop.Plugin.Misc.RigManagement.Models
{
    public class ViewCustomerOverviewModel
    {

        public int CustomerId { get; set; }

        //public string Email { get; set; }

        public string Name { get; set; }

        //public int RentalCount { get; set; }

        //public int PackJobCount { get; set; }

        public decimal? PackJobBalance { get; set; }

        public int TicketBalance { get; set; }

        public DateTime? FirstRental { get; set; }

        public bool HasCurrentLongTermRental { get; set; }

        //public int? CurrentRentalRigId { get; set; }
        //public int? CurrentRentalComponentId { get; set; }
        //public string CurrentRentalRigNameOrComponentSN { get; set; }

        public List<ViewCustomerRentalItem> CurrentRentalItems { get; set; }


    }

}