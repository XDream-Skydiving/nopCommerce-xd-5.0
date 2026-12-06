using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Models.Reports
{

    public partial record RentalWaitingListModel : BasePagedListModel<WaitingListCustomer>
    {
    }

    public partial record WaitingListCustomer : BaseNopEntityModel
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public List<CustomerAttributesModel> Attributes { get; set; }

        public DateTime? WaitingListAddedDate { get; set; }

        public bool ActiveWaiting { get; set; }

        public string FreshdeskTicketLink { get; set; }
    }

    public class CustomerAttributesModel
    {
        public string Name { get; set; }

        public string Value { get; set; }

    }
}