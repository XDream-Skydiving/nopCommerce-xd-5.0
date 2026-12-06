using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.Misc.RigManagement.Models.Popups
{
    public class RentalItemViewModel
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public int? RigId { get; set; }
        public int? ComponentId { get; set; }

        public string CustomerName { get; set; }

        public string CustomerEmail { get; set; }
        public string RigName { get; set; }
        public string ComponentSN { get; set; }

        [UIHint("DateNullable")]
        public DateTime? StartDate { get; set; }
        [UIHint("DateNullable")]
        public DateTime? EndDate { get; set; }

        public DateTime? StartDateMin { get; set; }


        public string Notification { get; set; }
        public string NotificationLevel { get; set; }

        public bool Success { get; set; }
    }
}
