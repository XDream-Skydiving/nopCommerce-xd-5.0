using Nop.Plugin.Misc.RigManagement.Models.Xero;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xero.NetStandard.OAuth2.Model.Accounting;

namespace Nop.Plugin.Misc.RigManagement.Services
{
    public interface IXeroRentalSyncService
    {
        Task<CreateRentalPeriodsFromInvoicesResult> SyncRentalInvoices(DateTime lastSyncDate);
        //Task<CreateRentalPeriodsFromInvoicesResult> CreateRentalPeriodsFromInvoices(List<Invoice> invoices);
    }
}