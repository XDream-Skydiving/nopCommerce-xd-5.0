using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Models.Payments
{

    public class WiseTransferRequest
    {
        
        public Int64 targetAccount { get; set; }
        public string quoteUuid { get; set; }
        public string customerTransactionId { get; set; }
        public Details details { get; set; }

        public class Details
        {
            public string reference { get; set; }
        }
    }

    public class WiseTransferFundRequest
    {
        public string type { get; set; }
    }

    public class WiseTransferFund
    {
        //https://docs.wise.com/api-docs/api-reference/transfer#fund
        public string type { get; set; }
        public string status { get; set; }
        public string? errorCode { get; set; }

        public string? errorMessage { get; set; }

        public string balanceTransactionId { get; set; } //Not specified in docs
    }

    public class WiseTransfer
    {
        public Int64 id { get; set; }
        public Int64 user { get; set; }
        public Int64 targetAccount { get; set; }
        public Int64? sourceAccount { get; set; }
        public Int64? quote { get; set; } //V1
        public string quoteUuid { get; set; } //V2
        public string status { get; set; }
        //public string reference { get; set; } //TODO: Deprecated, use details.reference instead
        public decimal rate { get; set; }
        public DateTime created { get; set; }
        public Int64 business { get; set; }
        //public Int64? transferRequest { get; set; } //TODO: Deprecated
        public Details details { get; set; }
        public bool hasActiveIssues { get; set; }
        public string sourceCurrency { get; set; }
        public decimal sourceValue { get; set; }
        public string targetCurrency { get; set; }
        public decimal targetValue { get; set; }
        public string customerTransactionId { get; set; }

        public class Details
        {
            public string reference { get; set; }
        }

    }
}
