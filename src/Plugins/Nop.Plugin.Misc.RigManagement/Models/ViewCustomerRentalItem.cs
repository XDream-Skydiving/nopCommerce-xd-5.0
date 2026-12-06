using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Models
{
    public class ViewCustomerRentalItem
    {
        public int Id { get; set; }

        public int? RigId { get; set; }

        public string RigName { get; set; }

        /// <summary>
        /// Gets or sets the Component Identifier.
        /// </summary>
        public int? ComponentId { get; set; }

        public string ComponentName { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public DateTime? CustomerNextRenewalDate { get; set; }

        //public string CustomerEmail { get; set; }

        /// <summary>
        /// Gets or sets the Start Date of the rental item.
        /// </summary>
        /// 
        [UIHint("DateNullable")] 
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the End Date of the rental item.
        /// </summary>
        [UIHint("DateNullable")] 
        public DateTime? EndDate { get; set; }
    }
}