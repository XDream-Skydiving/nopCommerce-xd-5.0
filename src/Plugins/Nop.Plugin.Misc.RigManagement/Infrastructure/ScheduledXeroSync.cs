using Nop.Plugin.Misc.RigManagement.Services;
using Nop.Services.Common;
using Nop.Services.ScheduleTasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Infrastructure
{
    public partial class ScheduledXeroSync : IScheduleTask
    {
        private readonly IXeroRentalSyncService _xeroRentalSyncService;
        public ScheduledXeroSync(IXeroRentalSyncService xeroRentalSyncService)
        {
            _xeroRentalSyncService = xeroRentalSyncService;
        }
        public async System.Threading.Tasks.Task ExecuteAsync()
        {
            await _xeroRentalSyncService.SyncRentalInvoices(DateTime.MinValue);
        }
    }
}
