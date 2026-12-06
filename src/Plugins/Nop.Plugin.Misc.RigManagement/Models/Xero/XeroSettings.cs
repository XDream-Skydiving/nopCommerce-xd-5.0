using Nop.Core.Configuration;
using System;

namespace Nop.Plugin.Misc.RigManagement.Models.Xero
{
    internal class XeroSettings : ISettings
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }

        public DateTime AccessTokenExpiry { get; set; }
    
        public string TenantId { get; set; }
    }
}