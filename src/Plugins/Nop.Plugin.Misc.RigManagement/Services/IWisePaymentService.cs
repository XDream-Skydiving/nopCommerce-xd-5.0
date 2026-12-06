using Newtonsoft.Json;
using Nop.Core;
using Nop.Plugin.Misc.RigManagement.Domain;
using Nop.Plugin.Misc.RigManagement.Entities.RentalsApi;
using Nop.Plugin.Misc.RigManagement.Models.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Nop.Plugin.Misc.RigManagement.Services
{
    public partial interface IWisePaymentService
    {

        Task<WiseQuote> GetQuote(double amount);

        Task<WiseTransfer> CreateTransfer(WiseQuote quote, Int64 recipientAccountId);

        Task<WiseTransferFund> FundTransfer(WiseTransfer transfer);

        Task<WiseRecipient> FindWiseRecipient(string email);

    }
}
