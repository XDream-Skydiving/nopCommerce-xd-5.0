using Nop.Plugin.Misc.RigManagement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xero.NetStandard.OAuth2.Model.Accounting;

namespace Nop.Plugin.Misc.RigManagement.Models.Xero
{
    public class CreateRentalPeriodsFromInvoicesResult
    {

        public CreateRentalPeriodsFromInvoicesResult() { 
            RentalPeriods = new List<RentalPeriod>();
            Errors = new List<string>();
        }

        public List<RentalPeriod> RentalPeriods { get; set; }

        public List<string> Errors { get; set; }

    }
}
